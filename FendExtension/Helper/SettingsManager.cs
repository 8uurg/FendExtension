using System.Collections.Generic;
using System.IO;
using Microsoft.CommandPalette.Extensions.Toolkit;


namespace FendExtension.Helper;

public class SettingsManager : JsonSettingsManager
{
    private static readonly string _namespace = "fend";

    private static string Namespaced(string propertyName) => $"{_namespace}.{propertyName}";

    public string GetFendPath()
    {
        // Assume the file is located on path, and can be executed as such.
        return "fend";
    }
}