// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using FendExtension.Helper;

namespace FendExtension;

public partial class FendExtensionCommandsProvider : CommandProvider
{
    private static SettingsManager settings = new SettingsManager();

    private readonly ListItem _listItem = new(new FendExtensionPage(settings))
    {
        Title = "Fend",
         MoreCommands = [new CommandContextItem(((SettingsManager)settings).Settings.SettingsPage)],
    };

    public FendExtensionCommandsProvider()
    {
        DisplayName = "Fend";
        Icon = IconHelpers.FromRelativePath("Assets\\icon-500.png");
    }

    public override ICommandItem[] TopLevelCommands()
    {
        return [_listItem];
    }

}
