#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace InventoryApp.UI;

partial class ProfileSettingsForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        SuspendLayout();

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(640, 560);
        Name = "ProfileSettingsForm";
        Text = "StockBuddy - Profile & Account Settings";
        ResumeLayout(false);
    }
}
