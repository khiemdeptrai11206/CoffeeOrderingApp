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

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1360, 850);
        this.MinimumSize = new System.Drawing.Size(900, 650);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "CoffeeOrderingApp - Mở bàn mới";
    }

    #endregion
}