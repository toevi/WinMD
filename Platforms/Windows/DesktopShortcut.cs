using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace WinMD.Platforms.Windows;

/// <summary>
/// Desktop shortcut for the Microsoft Store (MSIX) build. The icon Windows makes for a Store app refuses
/// dropped files, so this one points to the execution alias from Package.appxmanifest (winmd.exe), which
/// takes a file path like any program. Same approach as CUE Divider.
/// </summary>
internal static class DesktopShortcut
{
    public static void Create()
    {
        var alias = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            @"Microsoft\WindowsApps\winmd.exe");
        if (!File.Exists(alias))
            throw new FileNotFoundException(null, alias); // alias switched off in Windows settings

        // The package folder changes with every update and Explorer cannot see redirected AppData;
        // the package's LocalFolder is a real path that stays.
        var data = global::Windows.Storage.ApplicationData.Current.LocalFolder.Path;
        var picture = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "icon.ico"));
        // The desktop caches icons by path, so a changed icon needs a new file name.
        var icon = Path.Combine(data,
            $"icon-{Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(picture))[..8]}.ico");
        Directory.CreateDirectory(data);
        File.WriteAllBytes(icon, picture);

        var link = (IShellLinkW)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("00021401-0000-0000-C000-000000000046"))!)!;
        link.SetPath(alias);
        link.SetIconLocation(icon, 0);
        link.SetDescription("WinMD - Markdown editor");
        var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "WinMD.lnk");
        ((IPersistFile)link).Save(path, true);
        SHChangeNotify(0x2000, 0x1005, path, IntPtr.Zero); // SHCNE_UPDATEITEM, SHCNF_PATHW | SHCNF_FLUSH
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern void SHChangeNotify(int change, uint flags, string path, IntPtr unused);

    [ComImport, Guid("000214F9-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IShellLinkW
    {
        void GetPath(IntPtr file, int max, IntPtr data, uint flags);
        void GetIDList(out IntPtr pidl);
        void SetIDList(IntPtr pidl);
        void GetDescription(IntPtr name, int max);
        void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string name);
        void GetWorkingDirectory(IntPtr dir, int max);
        void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string dir);
        void GetArguments(IntPtr args, int max);
        void SetArguments([MarshalAs(UnmanagedType.LPWStr)] string args);
        void GetHotkey(out short key);
        void SetHotkey(short key);
        void GetShowCmd(out int cmd);
        void SetShowCmd(int cmd);
        void GetIconLocation(IntPtr path, int max, out int index);
        void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string path, int index);
        void SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string path, uint reserved);
        void Resolve(IntPtr window, uint flags);
        void SetPath([MarshalAs(UnmanagedType.LPWStr)] string path);
    }
}
