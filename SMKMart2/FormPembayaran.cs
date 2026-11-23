using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SMKMart2
{
    public partial class FormPembayaran : Form
    {
        public string MetodeTerpilih { get; private set; } = "Cash";

        public int UangDibayarkan { get; private set; } 

        public int Kembalian { get; private set; }

        public FormPembayaran()
        {
            InitializeComponent();
        }

        public FormPembayaran(int total)
        {
            InitializeComponent();
            UangDibayarkan = total;
            Kembalian = 0;
        }
    }
}
