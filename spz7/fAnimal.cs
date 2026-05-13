using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System;
using System.Windows.Forms;

namespace spz7
{
    public partial class fAnimal : Form
    {
        public Animal CurrentAnimal { get; set; }

        public fAnimal(Animal animal)
        {
            InitializeComponent();
            CurrentAnimal = animal;
        }

        private void fAnimal_Load(object sender, EventArgs e)
        {
            if (CurrentAnimal != null)
            {
                textBox1.Text = CurrentAnimal.Name;
                textBox2.Text = CurrentAnimal.Species;
                textBox3.Text = CurrentAnimal.Breed;
                numericUpDown1.Value = CurrentAnimal.AgeMonths;
                numericUpDown2.Value = (decimal)CurrentAnimal.Weight;
                numericUpDown3.Value = (decimal)CurrentAnimal.DailyFoodCost;
                checkBox1.Checked = CurrentAnimal.IsVaccinated;
                checkBox2.Checked = CurrentAnimal.IsPredator;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Будь ласка, введіть кличку та вид тварини!", "Помилка валідації",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CurrentAnimal.Name = textBox1.Text.Trim();
            CurrentAnimal.Species = textBox2.Text.Trim();
            CurrentAnimal.Breed = textBox3.Text.Trim();
            CurrentAnimal.AgeMonths = (int)numericUpDown1.Value;
            CurrentAnimal.Weight = (double)numericUpDown2.Value;
            CurrentAnimal.DailyFoodCost = (double)numericUpDown3.Value;
            CurrentAnimal.IsVaccinated = checkBox1.Checked;
            CurrentAnimal.IsPredator = checkBox2.Checked;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
