using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Diplomna_rabota
{
    public partial class QuantityForm : Form
    {
        public int SelectedQuantity { get; private set; } = 0;

        public QuantityForm(int maxQuantity)
        {
            InitializeComponent();

            Label label = new Label
            {
                Text = "Изберете количество:",
                AutoSize = true,
                Location = new System.Drawing.Point(20, 20)
            };
            this.Controls.Add(label);

            NumericUpDown numericUpDown = new NumericUpDown
            {
                Minimum = 1,
                Maximum = maxQuantity,
                Value = 1,
                Location = new System.Drawing.Point(20, 50),
                Width = 100
            };
            this.Controls.Add(numericUpDown);

            Button okButton = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new System.Drawing.Point(20, 90),
                Width = 80
            };
            this.Controls.Add(okButton);

            okButton.Click += (sender, e) =>
            {
                SelectedQuantity = (int)numericUpDown.Value;
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ClientSize = new System.Drawing.Size(180, 140);
            this.Text = "Избор на количество";
        }
    }
}
