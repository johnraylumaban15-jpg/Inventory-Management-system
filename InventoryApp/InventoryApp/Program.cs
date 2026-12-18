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

        try
        {
            using var testConn = DatabaseHelper.CreateConnection();
            testConn.Open();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Cannot connect to SQL Server:\n{ex.Message}",
                "Database Connection Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        var authDL = new AuthDL();
        var authBL = new AuthBL(authDL);

        var inventoryDL = new InventoryDL();
        var inventoryBL = new InventoryBL(inventoryDL);

        Application.Run(new SignInForm(authBL, inventoryBL));
    }
}
