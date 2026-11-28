using System;
using System.Windows.Forms;
using InventoryApp.BL;
using InventoryApp.UI;

namespace InventoryApp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var authBL = new AuthBL();
        var inventoryBL = new InventoryBL();

        Application.Run(new SignInForm(authBL, inventoryBL));
    }
}