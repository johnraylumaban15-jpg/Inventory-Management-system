using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace InventoryApp.UI;

partial class SignUpForm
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
        ClientSize = new Size(340, 230);
        Name = "SignUpForm";
        Text = "SignUpForm";
        Load += SignUpForm_Load;
        ResumeLayout(false);
    }
}