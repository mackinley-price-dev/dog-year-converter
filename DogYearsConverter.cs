//Author : Mackinley Price
//Date Created : 2026-09-21
//Last Modified : 2026-09-26
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DogYearsConverter
{
    public partial class DogYearsConverterForm : Form
    {
        public DogYearsConverterForm()
        {
            InitializeComponent();
            resetBtn_Click();
        }
        /// <summary>
        /// clear errors associated with the input widgets 
        /// </summary>
        void ClearErrors()
        {
            errorToolTip.Hide(yearsSpinner);
            errorToolTip.Hide(sizeComboBox);
        }

        /// <summary>
        /// Clear the form and reset inputs 
        /// </summary>
        private void resetBtn_Click(object sender = null, EventArgs e = null)
        {
            outputAgeLabel.Text = "";
            ageCategoryLabel.Text = "";
            dogImgBox.Image = null;
            yearsSpinner.Value = 0;
            monthSpinner.Value = 0;
            sizeComboBox.SelectedIndex = 0;
        }
        /// <summary>
        /// Show dogs age based on their human age 
        /// </summary>
        private void calcBtn_Click(object sender, EventArgs e)
        {
            ClearErrors();
            //Validation 
            if (yearsSpinner.Value == 0 && monthSpinner.Value == 0)
            {
                errorToolTip.Show("Please enter your dog's age.", yearsSpinner, 4000);
            }
            else if (sizeComboBox.SelectedIndex == 0)
            {
                errorToolTip.Show("Please enter your dog's size.", sizeComboBox, 4000);
            }
            else
            {
                //Get age of dog in human years
                int justYears = (int)yearsSpinner.Value;
                int justMonths = (int)monthSpinner.Value;
                double yearMonth = justYears + (justMonths / 12.0);


                //Calculation for different sized dogs 
                double dogAge = 0;
                //Large 
                if (sizeComboBox.SelectedIndex == 1)
                {
                    if (yearMonth <= 2)
                    {
                        dogAge = 9 * yearMonth;
                    }
                    else if (yearMonth > 2)
                    {
                        dogAge = 5.5 * yearMonth + 7;
                    }
                }
                //Medium
                if (sizeComboBox.SelectedIndex == 2)
                {
                    if (yearMonth <= 2)
                    {
                        dogAge = 10.5 * yearMonth;
                    }
                    else if (yearMonth > 2)
                    {
                        dogAge = 4 * yearMonth + 13;
                    }
                }
                //Small
                if (sizeComboBox.SelectedIndex == 3)
                {
                    if (yearMonth <= 1)
                    {
                        dogAge = 12 * yearMonth;
                    }
                    else if (yearMonth > 1)
                    {
                        dogAge = 5 * yearMonth + 7;
                    }
                }

                //Categorizing dog 
                if (dogAge <= 17)
                {
                    ageCategoryLabel.Text = "Your dog is a puppy!";
                    dogImgBox.Image = Properties.Resources.puppy;
                }
                else if (dogAge <= 50)
                {
                    ageCategoryLabel.Text = "Your dog is fully grown!";
                    dogImgBox.Image = Properties.Resources.grown;
                }
                else if (dogAge <= 130)
                {
                    ageCategoryLabel.Text = "Your dog is a senior!";
                    dogImgBox.Image = Properties.Resources.senior;
                }
                else
                {
                    ageCategoryLabel.Text = "Your dog is the oldest dog in the world!";
                    dogImgBox.Image = Properties.Resources.oldest;
                }

                //Calculate back into years and months 
                double justDogYears = Math.Floor(dogAge);
                double fractionalPart = dogAge - justDogYears;
                double justDogMonths = Math.Floor(fractionalPart * 12);

                outputAgeLabel.Text = ($"Your dog is {justDogYears} {(justDogYears == 1? "year" : "years")} and {justDogMonths} {(justDogMonths == 1 ? "month" : "months")} old!");
            }
        }

    }
}
