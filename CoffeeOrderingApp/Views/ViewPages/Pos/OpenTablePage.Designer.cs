using System.ComponentModel;

namespace CoffeeOrderingApp.Views.POS;

partial class OpenTablePage
{
    private IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        SuspendLayout();
        // 
        // OpenTablePage
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(1360, 850);
        MinimumSize = new System.Drawing.Size(900, 650);
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "CoffeeOrderingApp - Mở bàn mới";
        Load += OpenTablePage_Load;
        ResumeLayout(false);
    }

    #endregion
}