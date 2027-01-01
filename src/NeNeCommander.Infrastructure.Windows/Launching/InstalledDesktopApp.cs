using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using Windows.ApplicationModel;
using Windows.Management.Deployment;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Infrastructure.Windows.Launching;

/// <summary>Desktop application declared by a package installed for the current user.</summary>
public sealed record InstalledDesktopApp
{
    internal InstalledDesktopApp(string name, string folder, string executable, string applicationId)
    {
        Name = name;
        Folder = folder;
        Executable = executable;
        ApplicationId = applicationId;
    }

    /// <summary>Gets the display name used in the picker.</summary>
    public string Name { get; }

    /// <summary>Gets the current installation root.</summary>
    public string Folder { get; }

    /// <summary>Gets the admitted executable from this installation.</summary>
    public string Executable { get; }

    internal string ApplicationId { get; }

    internal static IReadOnlyList<InstalledDesktopApp> Find(CancellationToken token)
    {
        try
        {
            PackageManager manager = new();
            IEnumerable<Package> packages = manager.FindPackagesForUser(string.Empty);
            List<InstalledDesktopApp> choices = [];
            foreach (Package package in packages.Take(2048))
            {
                token.ThrowIfCancellationRequested();
                ReadPackage(package, choices);
            }
            return choices.OrderBy(item => item.Name, StringComparer.CurrentCultureIgnoreCase).ToList().AsReadOnly();
        }
        catch (COMException)
        {
            return [];
        }
        catch (UnauthorizedAccessException)
        {
            return [];
        }
        catch (ArgumentException)
        {
            return [];
        }
    }

    private static void ReadPackage(Package package, List<InstalledDesktopApp> choices)
    {
        try
        {
            if (package.IsFramework || package.IsResourcePackage || package.IsBundle ||
                FileSystemPath.Parse(package.InstalledPath) is not PathParseSuccess { Path: WindowsLocalPath folder })
            {
                return;
            }
            string file = Path.Combine(folder.CanonicalText, "AppxManifest.xml");
            using FileStream stream = new(file, FileMode.Open, FileAccess.Read, FileShare.Read);
            using XmlReader reader = XmlReader.Create(stream, new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                MaxCharactersInDocument = 1024 * 1024,
            });
            XDocument manifest = XDocument.Load(reader);
            AddApplications(manifest, package, folder.CanonicalText, choices);
        }
        catch (IOException)
        {
            return;
        }
        catch (XmlException)
        {
            return;
        }
        catch (UnauthorizedAccessException)
        {
            return;
        }
        catch (COMException)
        {
            return;
        }
        catch (InvalidOperationException)
        {
            return;
        }
    }

    private static void AddApplications(XDocument document, Package package, string folder, List<InstalledDesktopApp> choices)
    {
        XNamespace ns = "http://schemas.microsoft.com/appx/manifest/foundation/windows10";
        IEnumerable<XElement> nodes = document.Elements(ns + "Package").Elements(ns + "Applications").Elements(ns + "Application");
        foreach (XElement node in nodes.Take(64))
        {
            string? relative = (string?)node.Attribute("Executable");
            if ((string?)node.Attribute("EntryPoint") != "Windows.FullTrustApplication" ||
                (string?)node.Attribute("Id") is not { Length: > 0 } app || string.IsNullOrEmpty(relative) ||
                !relative.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) || Path.IsPathRooted(relative))
            {
                continue;
            }
            string executable = Path.Combine(folder, relative);
            if (FileSystemPath.Parse(executable) is PathParseSuccess { Path: WindowsLocalPath path } &&
                path.CanonicalText == executable && File.Exists(executable))
            {
                string name = package.DisplayName;
                choices.Add(new InstalledDesktopApp(string.IsNullOrWhiteSpace(name) ? app : name,
                    folder, executable, package.Id.FamilyName + "!" + app));
            }
        }
    }
}
