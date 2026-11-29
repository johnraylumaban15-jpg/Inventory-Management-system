using System;
using System.Windows.Forms;
using InventoryApp.BL;
using InventoryApp.DL;
using InventoryApp.UI;

namespace InventoryApp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var authDL = new AuthDL();
        var authBL = new AuthBL(authDL);
        var inventoryBL = new InventoryBL();

        Application.Run(new SignInForm(authBL, inventoryBL));
    }
}