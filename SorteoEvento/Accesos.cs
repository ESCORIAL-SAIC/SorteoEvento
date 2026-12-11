using System.Diagnostics;

namespace SorteoEvento;

// Crea el acceso directo del escritorio la primera vez que se abre la app.
// ponytail: en Windows usa PowerShell; el ícono es el del exe. Si se borra el acceso, no se recrea.
public static class Accesos
{
    public static void CrearSiFalta()
    {
        try
        {
            var marca = Path.Combine(Path.GetDirectoryName(Settings.ArchivoConfig)!, "acceso_creado");
            if (File.Exists(marca)) return;
            var exe = Environment.ProcessPath!;
            var escritorio = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            if (!Directory.Exists(escritorio)) return;
            if (OperatingSystem.IsWindows())
            {
                var lnk = Path.Combine(escritorio, "Sorteo Evento.lnk");
                var ps = $"$s=(New-Object -ComObject WScript.Shell).CreateShortcut('{lnk.Replace("'", "''")}');" +
                         $"$s.TargetPath='{exe.Replace("'", "''")}';$s.Save()";
                Process.Start(new ProcessStartInfo("powershell", $"-NoProfile -Command \"{ps}\"") { CreateNoWindow = true })?.WaitForExit(5000);
            }
            else if (OperatingSystem.IsLinux())
            {
                var d = Path.Combine(escritorio, "sorteoevento.desktop");
                File.WriteAllText(d,
                    $"[Desktop Entry]\nType=Application\nName=Sorteo Evento\nExec=\"{exe}\"\nIcon=sorteoevento\nTerminal=false\nCategories=Utility;\n");
                File.SetUnixFileMode(d, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
            }
            Directory.CreateDirectory(Path.GetDirectoryName(marca)!);
            File.WriteAllText(marca, "");
        }
        catch { /* sin acceso directo no se rompe nada */ }
    }
}
