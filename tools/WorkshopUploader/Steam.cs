// The handful of Steamworks calls the uploader needs, called straight from steam_api64.dll
// (the copy that ships with Probably Stolen, Steamworks SDK 1.63).
//
// Signatures, struct layouts and the start-up sequence mirror Steamworks.NET 2025.163, the
// wrapper the game itself uses with this DLL. Strings are passed as UTF-8 by hand, because
// .NET Framework would otherwise marshal them in the Windows code page.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace NicotineHustleWorkshopUploader
{
    internal sealed class SteamException : Exception
    {
        public SteamException(string message) : base(message) { }
    }

    internal struct CreateResult
    {
        public int Result;
        public ulong PublishedFileId;
        public bool NeedsLegalAgreement;
    }

    internal struct SubmitResult
    {
        public int Result;
        public bool NeedsLegalAgreement;
    }

    internal static class Steam
    {
        public const ulong InvalidUpdateHandle = ulong.MaxValue; // k_UGCUpdateHandleInvalid
        public const int ResultOK = 1;                           // k_EResultOK

        public const int VisibilityPublic = 0;
        public const int VisibilityFriendsOnly = 1;
        public const int VisibilityPrivate = 2;
        public const int VisibilityUnlisted = 3;

        private const int WorkshopFileTypeCommunity = 0;
        private const int CallCompletedId = 703;      // SteamAPICallCompleted_t
        private const int CreateItemResultId = 3403;  // CreateItemResult_t
        private const int SubmitItemResultId = 3404;  // SubmitItemUpdateResult_t

        // The interface versions Steamworks.NET 2025.163 checks at start-up (SteamAPI.InitEx).
        private static readonly string[] InterfaceVersions =
        {
            "SteamUtils010", "SteamNetworkingUtils004", "STEAMAPPS_INTERFACE_VERSION008", "SteamFriends018",
            "STEAMHTMLSURFACE_INTERFACE_VERSION_005", "STEAMHTTP_INTERFACE_VERSION003", "SteamInput006",
            "STEAMINVENTORY_INTERFACE_V003", "SteamMatchMakingServers002", "SteamMatchMaking009",
            "STEAMMUSIC_INTERFACE_VERSION001", "SteamNetworkingMessages002", "SteamNetworkingSockets012",
            "SteamNetworking006", "STEAMPARENTALSETTINGS_INTERFACE_VERSION001", "SteamParties002",
            "STEAMREMOTEPLAY_INTERFACE_VERSION003", "STEAMREMOTESTORAGE_INTERFACE_VERSION016",
            "STEAMSCREENSHOTS_INTERFACE_VERSION003", "STEAMUGC_INTERFACE_VERSION021",
            "STEAMUSERSTATS_INTERFACE_VERSION013", "SteamUser023", "STEAMVIDEO_INTERFACE_V007",
        };

        private static bool initialized;
        private static int pipe;
        private static IntPtr ugc;
        private static IntPtr callbackMsg;

        /// <summary>Connects to the running Steam app. Returns null on success, otherwise the reason.</summary>
        public static string Init()
        {
            var versions = new StringBuilder();
            foreach (string v in InterfaceVersions) versions.Append(v).Append('\0');

            IntPtr error = Marshal.AllocHGlobal(1024); // SteamErrMsg
            try
            {
                Marshal.WriteByte(error, 0, 0);
                int result;
                using (var list = new Utf8(versions.ToString()))
                    result = SteamInternal_SteamAPI_Init(list.Ptr, error);
                if (result != 0)
                {
                    string detail = Utf8.Read(error);
                    return InitResultText(result) + (string.IsNullOrEmpty(detail) ? "" : " (" + detail + ")");
                }
            }
            finally
            {
                Marshal.FreeHGlobal(error);
            }
            initialized = true;

            int user = SteamAPI_GetHSteamUser();
            pipe = SteamAPI_GetHSteamPipe();
            if (pipe == 0) return "Steam gave no connection pipe.";

            IntPtr client;
            using (var v = new Utf8("SteamClient023")) client = SteamInternal_CreateInterface(v.Ptr);
            if (client == IntPtr.Zero) return "Steam's client interface (SteamClient023) is not available.";
            using (var v = new Utf8("STEAMUGC_INTERFACE_VERSION021")) ugc = SteamAPI_ISteamClient_GetISteamUGC(client, user, pipe, v.Ptr);
            if (ugc == IntPtr.Zero) return "Steam's Workshop interface (STEAMUGC_INTERFACE_VERSION021) is not available.";

            SteamAPI_ManualDispatch_Init();
            callbackMsg = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(CallbackMsg_t)));
            return null;
        }

        public static void Shutdown()
        {
            if (!initialized) return;
            initialized = false;
            SteamAPI_Shutdown();
            if (callbackMsg != IntPtr.Zero)
            {
                Marshal.FreeHGlobal(callbackMsg);
                callbackMsg = IntPtr.Zero;
            }
        }

        public static CreateResult CreateItem(uint appId)
        {
            ulong call = SteamAPI_ISteamUGC_CreateItem(ugc, appId, WorkshopFileTypeCommunity);
            var r = Wait<CreateItemResult_t>(call, CreateItemResultId, TimeSpan.FromMinutes(2), null);
            return new CreateResult
            {
                Result = r.m_eResult,
                PublishedFileId = r.m_nPublishedFileId,
                NeedsLegalAgreement = r.m_bUserNeedsToAcceptWorkshopLegalAgreement,
            };
        }

        public static ulong StartItemUpdate(uint appId, ulong publishedFileId)
        {
            return SteamAPI_ISteamUGC_StartItemUpdate(ugc, appId, publishedFileId);
        }

        public static bool SetItemTitle(ulong handle, string title)
        {
            using (var s = new Utf8(title)) return SteamAPI_ISteamUGC_SetItemTitle(ugc, handle, s.Ptr);
        }

        public static bool SetItemDescription(ulong handle, string description)
        {
            using (var s = new Utf8(description)) return SteamAPI_ISteamUGC_SetItemDescription(ugc, handle, s.Ptr);
        }

        /// <summary>The language of the title and description set in this update (Steam API code, e.g. "russian").</summary>
        public static bool SetItemUpdateLanguage(ulong handle, string language)
        {
            using (var s = new Utf8(language)) return SteamAPI_ISteamUGC_SetItemUpdateLanguage(ugc, handle, s.Ptr);
        }

        public static bool SetItemVisibility(ulong handle, int visibility)
        {
            return SteamAPI_ISteamUGC_SetItemVisibility(ugc, handle, visibility);
        }

        public static bool SetItemContent(ulong handle, string folder)
        {
            using (var s = new Utf8(folder)) return SteamAPI_ISteamUGC_SetItemContent(ugc, handle, s.Ptr);
        }

        public static bool SetItemPreview(ulong handle, string file)
        {
            using (var s = new Utf8(file)) return SteamAPI_ISteamUGC_SetItemPreview(ugc, handle, s.Ptr);
        }

        public static bool SetItemTags(ulong handle, IList<string> tags)
        {
            var strings = new List<Utf8>();
            IntPtr array = IntPtr.Zero, param = IntPtr.Zero;
            try
            {
                foreach (string tag in tags) strings.Add(new Utf8(tag));
                array = Marshal.AllocHGlobal(IntPtr.Size * Math.Max(1, strings.Count));
                for (int i = 0; i < strings.Count; i++) Marshal.WriteIntPtr(array, i * IntPtr.Size, strings[i].Ptr);
                var p = new SteamParamStringArray_t { m_ppStrings = array, m_nNumStrings = strings.Count };
                param = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(SteamParamStringArray_t)));
                Marshal.StructureToPtr(p, param, false);
                return SteamAPI_ISteamUGC_SetItemTags(ugc, handle, param, false);
            }
            finally
            {
                if (param != IntPtr.Zero) Marshal.FreeHGlobal(param);
                if (array != IntPtr.Zero) Marshal.FreeHGlobal(array);
                foreach (Utf8 s in strings) s.Dispose();
            }
        }

        /// <summary>Sends the update and waits for it; <paramref name="progress"/> gets (status, bytes done, bytes total).</summary>
        public static SubmitResult SubmitItemUpdate(ulong handle, string changeNote, Action<int, ulong, ulong> progress)
        {
            ulong call;
            using (var s = new Utf8(changeNote)) call = SteamAPI_ISteamUGC_SubmitItemUpdate(ugc, handle, s.Ptr);
            var r = Wait<SubmitItemUpdateResult_t>(call, SubmitItemResultId, TimeSpan.FromMinutes(30), () =>
            {
                int status = SteamAPI_ISteamUGC_GetItemUpdateProgress(ugc, handle, out ulong done, out ulong total);
                progress?.Invoke(status, done, total);
            });
            return new SubmitResult
            {
                Result = r.m_eResult,
                NeedsLegalAgreement = r.m_bUserNeedsToAcceptWorkshopLegalAgreement,
            };
        }

        /// <summary>Pumps Steam's callback queue until the given call result arrives (manual dispatch, like Steamworks.NET).</summary>
        private static T Wait<T>(ulong call, int expectedCallback, TimeSpan timeout, Action tick) where T : struct
        {
            if (call == 0) throw new SteamException("Steam did not accept the request (invalid call handle)."); // k_uAPICallInvalid
            var clock = Stopwatch.StartNew();
            while (clock.Elapsed < timeout)
            {
                SteamAPI_ManualDispatch_RunFrame(pipe);
                while (SteamAPI_ManualDispatch_GetNextCallback(pipe, callbackMsg))
                {
                    try
                    {
                        var msg = (CallbackMsg_t)Marshal.PtrToStructure(callbackMsg, typeof(CallbackMsg_t));
                        if (msg.m_iCallback != CallCompletedId) continue;
                        var completed = (SteamAPICallCompleted_t)Marshal.PtrToStructure(msg.m_pubParam, typeof(SteamAPICallCompleted_t));
                        if (completed.m_hAsyncCall != call) continue;

                        IntPtr buffer = Marshal.AllocHGlobal((int)completed.m_cubParam);
                        try
                        {
                            bool got = SteamAPI_ManualDispatch_GetAPICallResult(pipe, call, buffer, (int)completed.m_cubParam,
                                completed.m_iCallback, out bool ioFailure);
                            if (!got || ioFailure)
                                throw new SteamException("Steam lost the connection while answering. Check your internet and try again.");
                            if (completed.m_iCallback != expectedCallback)
                                throw new SteamException("Steam sent an unexpected answer (callback " + completed.m_iCallback + ").");
                            return (T)Marshal.PtrToStructure(buffer, typeof(T));
                        }
                        finally
                        {
                            Marshal.FreeHGlobal(buffer);
                        }
                    }
                    finally
                    {
                        SteamAPI_ManualDispatch_FreeLastCallback(pipe);
                    }
                }
                tick?.Invoke();
                Thread.Sleep(100);
            }
            throw new SteamException("Steam did not answer in time. Check your internet and try again.");
        }

        private static string InitResultText(int result)
        {
            switch (result)
            {
                case 1: return "Steam could not start (generic failure)";
                case 2: return "Steam is not running, or is not signed in";
                case 3: return "the Steam app is older than the game's Steam library; update Steam";
                default: return "Steam start-up failed with code " + result;
            }
        }

        /// <summary>Readable text for the EResult codes the Workshop calls return (from the Steamworks docs).</summary>
        public static string Describe(int result)
        {
            string text;
            switch (result)
            {
                case 2: text = "Steam reported a generic failure. Try again in a few minutes."; break;
                case 3: text = "No connection to Steam."; break;
                case 8: text = "One of the fields (title, description, tags, preview) was not accepted."; break;
                case 9: text = "Steam could not find the uploaded file or folder."; break;
                case 10: text = "Steam is busy. Try again in a few minutes."; break;
                case 14: text = "You already have a Workshop item with that name."; break;
                case 15: text = "Access denied. If you are updating, make sure published_id.txt is an item of yours."; break;
                case 16: text = "The request timed out. Try again."; break;
                case 17: text = "This account has a VAC or game ban and cannot upload to this Workshop."; break;
                case 20: text = "The Workshop servers are having problems. Try again later."; break;
                case 21: text = "You are not signed in to Steam."; break;
                case 24: text = "This account is currently restricted from uploading (hub ban, account lock or community ban)."; break;
                case 25: text = "Your Steam Cloud quota is full. Remove some Workshop items and try again."; break;
                case 29: text = "This upload was already done. Refresh the Workshop page."; break;
                case 33: text = "Steam could not lock the item. Try again in a minute."; break;
                case 44: text = "A recent password or email change blocks uploads for a few days (usually 5, up to 30)."; break;
                default: text = "See https://partner.steamgames.com/doc/api/steam_api#EResult for this code."; break;
            }
            return "EResult " + result + ": " + text;
        }

        // ---- interop ----

        private sealed class Utf8 : IDisposable
        {
            public readonly IntPtr Ptr;

            public Utf8(string text)
            {
                byte[] bytes = Encoding.UTF8.GetBytes(text ?? "");
                Ptr = Marshal.AllocHGlobal(bytes.Length + 1);
                Marshal.Copy(bytes, 0, Ptr, bytes.Length);
                Marshal.WriteByte(Ptr, bytes.Length, 0);
            }

            public void Dispose() => Marshal.FreeHGlobal(Ptr);

            public static string Read(IntPtr p)
            {
                if (p == IntPtr.Zero) return null;
                int n = 0;
                while (Marshal.ReadByte(p, n) != 0) n++;
                var bytes = new byte[n];
                Marshal.Copy(p, bytes, 0, n);
                return Encoding.UTF8.GetString(bytes);
            }
        }

        [StructLayout(LayoutKind.Sequential, Pack = 8)]
        private struct CallbackMsg_t
        {
            public int m_hSteamUser;
            public int m_iCallback;
            public IntPtr m_pubParam;
            public int m_cubParam;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 8)]
        private struct SteamAPICallCompleted_t
        {
            public ulong m_hAsyncCall;
            public int m_iCallback;
            public uint m_cubParam;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 8)]
        private struct CreateItemResult_t
        {
            public int m_eResult;
            public ulong m_nPublishedFileId;
            [MarshalAs(UnmanagedType.I1)] public bool m_bUserNeedsToAcceptWorkshopLegalAgreement;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 8)]
        private struct SubmitItemUpdateResult_t
        {
            public int m_eResult;
            [MarshalAs(UnmanagedType.I1)] public bool m_bUserNeedsToAcceptWorkshopLegalAgreement;
            public ulong m_nPublishedFileId;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 8)]
        private struct SteamParamStringArray_t
        {
            public IntPtr m_ppStrings;
            public int m_nNumStrings;
        }

        private const string Dll = "steam_api64";

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SteamInternal_SteamAPI_Init(IntPtr pszInternalCheckInterfaceVersions, IntPtr pOutErrMsg);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SteamAPI_Shutdown();

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SteamAPI_GetHSteamUser();

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SteamAPI_GetHSteamPipe();

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr SteamInternal_CreateInterface(IntPtr ver);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr SteamAPI_ISteamClient_GetISteamUGC(IntPtr self, int hSteamUser, int hSteamPipe, IntPtr pchVersion);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SteamAPI_ManualDispatch_Init();

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SteamAPI_ManualDispatch_RunFrame(int hSteamPipe);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool SteamAPI_ManualDispatch_GetNextCallback(int hSteamPipe, IntPtr pCallbackMsg);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SteamAPI_ManualDispatch_FreeLastCallback(int hSteamPipe);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool SteamAPI_ManualDispatch_GetAPICallResult(int hSteamPipe, ulong hSteamAPICall, IntPtr pCallback,
            int cubCallback, int iCallbackExpected, [MarshalAs(UnmanagedType.I1)] out bool pbFailed);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern ulong SteamAPI_ISteamUGC_CreateItem(IntPtr self, uint nConsumerAppId, int eFileType);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern ulong SteamAPI_ISteamUGC_StartItemUpdate(IntPtr self, uint nConsumerAppId, ulong nPublishedFileID);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool SteamAPI_ISteamUGC_SetItemTitle(IntPtr self, ulong handle, IntPtr pchTitle);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool SteamAPI_ISteamUGC_SetItemDescription(IntPtr self, ulong handle, IntPtr pchDescription);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool SteamAPI_ISteamUGC_SetItemUpdateLanguage(IntPtr self, ulong handle, IntPtr pchLanguage);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool SteamAPI_ISteamUGC_SetItemVisibility(IntPtr self, ulong handle, int eVisibility);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool SteamAPI_ISteamUGC_SetItemTags(IntPtr self, ulong updateHandle, IntPtr pTags,
            [MarshalAs(UnmanagedType.I1)] bool bAllowAdminTags);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool SteamAPI_ISteamUGC_SetItemContent(IntPtr self, ulong handle, IntPtr pszContentFolder);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool SteamAPI_ISteamUGC_SetItemPreview(IntPtr self, ulong handle, IntPtr pszPreviewFile);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern ulong SteamAPI_ISteamUGC_SubmitItemUpdate(IntPtr self, ulong handle, IntPtr pchChangeNote);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SteamAPI_ISteamUGC_GetItemUpdateProgress(IntPtr self, ulong handle,
            out ulong punBytesProcessed, out ulong punBytesTotal);
    }
}
