
using System;
using System.Windows.Forms;

namespace CoffeeOrderingApp.Views.POS;

public partial class OrderPage : Form
{
    public OrderPage()
    {
        InitializeComponent();
        BuildLayout();
        WireEvents();
    }

    private void WireEvents()
    {
        if (_btnBack != null)
        {
            _btnBack.Click += (s, e) => Close();
        }
    }
}