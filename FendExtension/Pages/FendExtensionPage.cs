// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using FendExtension.Helper;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;

namespace FendExtension;

public sealed partial class FendExtensionPage : DynamicListPage
{
    private readonly Lock _resultsLock = new();

    private readonly List<ListItem> _items = [
        new ListItem(new NoOpCommand()) { 
            Title = "Waiting for input",
            Icon = IconHelpers.FromRelativePath("Assets\\Icon500.png")
        }
    ];
    private readonly SettingsManager _settings;

    public FendExtensionPage(SettingsManager settings)
    {
        Icon = IconHelpers.FromRelativePath("Assets\\Icon500.png");
        Title = "Fend";
        Name = "Open";
        _settings = settings;
    }

    public override IListItem[] GetItems()
    {
        return _items.ToArray();
    }
    // new ListItem(new NoOpCommand()) { Title = "TODO: Implement your extension here" }

    private string? RunFend(string query) {
        var process = new Process();
        var processStartInfo = new ProcessStartInfo();
        processStartInfo.CreateNoWindow = true;
        processStartInfo.RedirectStandardOutput = true;
        processStartInfo.RedirectStandardInput = true;
        processStartInfo.StandardOutputEncoding = Encoding.UTF8;
        processStartInfo.UseShellExecute = false;
        processStartInfo.FileName = _settings.GetFendPath();

        process.StartInfo = processStartInfo;
        process.Start();

        // Provide query through standard input
        process.StandardInput.WriteLine(query);

        // Close the StandardInput to signal no further input
        process.StandardInput.Close();

        // Take whatever Fend emits
        string output = process.StandardOutput.ReadToEnd();

        // Wait for Fend to exit
        process.WaitForExit();

        return output.Trim();
    }

    public void UpdateResults(string query, string? result)
    {
        if (result == null)
        {
            result = "Error!";
        }

        // Empty string usually indicates an incomplete expression, or something without output
        // but providing the empty string sets the title to "Copy", which we wish to avoid.
        if (result == "")
        {
            result = " ";
        }

        lock (_resultsLock)
        {
            this._items.Clear();

            // Construct a result entry & replace it
            var result_command = new ListItem(new CopyTextCommand(result))
            {
                Title = result,
                Subtitle = query,
            };

            this._items.Add(result_command);
        }

        RaiseItemsChanged(this._items.Count);
    }

    public override void UpdateSearchText(string oldSearch, string newSearch)
    {
        if (oldSearch == newSearch)
        {
            // Nothing has changed. Keep things as is.
            return;
        }

        string? result = "Placeholder";

        try
        {
            result = RunFend(newSearch);
        }
        catch(Exception e)
        {
            result = "Exception! " + e.ToString();
        }

        UpdateResults(newSearch, result);
    }
}
