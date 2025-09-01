using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Text.RegularExpressions;

namespace DSH_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public string searchText = "", searchNext = "";

        /*Kur klikohet butoni Read do hapet nje FileDialog qe do te bej te mundshem qe perdoruesi te zgjedh nje file nga PC dhe ai file te hapet ne textBox(txtYourFile).
          Po ashtu eshte bere menagjimi i perjashtimeve: nese file nuk egziston, eshte i zbrazet apo ndonje perjashtimi tjeter qe mund te egzistoj.
        */
        private void btnRead_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                StreamReader readFile = new StreamReader(ofd.FileName, Encoding.Default);
                txtYourFile.Text = readFile.ReadToEnd();
                txtFilePath.Text = ofd.FileName;
            }

            try
            {
                if (!File.Exists(ofd.FileName))
                {
                    throw new FileNotFoundException();
                }

                if (txtYourFile.Text == "")
                {
                    throw new EmptyFileException();
                }
            }
            catch (FileNotFoundException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (EmptyFileException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //Kur klikohet butoni Find do selektohen te gjitha pershtatjet e mundshme, nese kerkimi nuk ka pasur sukses ose ka mbaruar do te shfaqet mesazhi "The search is over because there may be no matches left!"
        private void btnFind_Click(object sender, EventArgs e)
        {
            if (txtSearchedText.Text != "") 
            {
                if (searchText != txtSearchedText.Text || searchNext.Length == 0)
                {
                    searchNext = txtYourFile.Text;
                }

                searchText = txtSearchedText.Text;
                int index;

                if (searchNext.Contains(searchText))
                {
                    txtYourFile.Focus();
                    index = searchNext.IndexOf(searchText);
                    txtYourFile.SelectionStart = txtYourFile.Text.IndexOf(searchNext) + index;
                    txtYourFile.SelectionLength = searchText.Length;
                    searchNext = searchNext.Substring(index + searchText.Length);
                }

                else
                {
                    MessageBox.Show("The search is over because there may be no matches left!");
                }
            }

            else
            {
                MessageBox.Show("Please fill out the information first.");
            }
        }
    

        //Kur klikohet butoni Count do paraqitet gjatesia e tekstit qe ka shtuar perdoruesi ne textBox(txtYourText) dhe me ane te Regex hapsirat jane menjanuar
        private void btnCount_Click(object sender, EventArgs e)
        {
            string text = txtYourText.Text;
            text = Regex.Replace(text, @"\s", "");
            lblResults.Text = "Results of count: " + text.Length;
        }

        //Kur klikohet butoni Replace do kerkohet ne textBox(txtYourFile) teksti qe perdoruesi ka shtuar ne txtFrom dhe do te zevendesohet me ate ne txtTo
        private void btnReplace_Click(object sender, EventArgs e)
        {
            if (txtFrom.Text != "" && txtTo.Text != "")
            {
                txtYourFile.Text = txtYourFile.Text.Replace(txtFrom.Text, txtTo.Text);
            }
        }

        /*Kur klikohet butoni Save do hapet nje SaveFileDialog qe do ja mundesoj perdoruesit qe ndryshimet qe ka bere ne tekst ti ruaj ne nje file te ri.
         Po ashtu jane menagjur perjashtimet: Nese emri i fajllit ose i direktoriumit eshte me i gjate se sa eshte kerkuar atehere fajlli nuk do te ruhet
         dhe perdoruesit do t'i paraqitet nje mesazh per ta lajmruar mbi perjashtimin
        */
        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            try
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string directoryName = Path.GetDirectoryName(sfd.FileName);
                    if (sfd.FileName.Length < 100 && directoryName.Length < 150)
                    {
                        using (Stream s = File.Open(sfd.FileName, FileMode.CreateNew))
                        using (StreamWriter sw = new StreamWriter(s))
                        {
                            sw.Write(txtYourFile.Text);
                        }
                    }
                    else
                    {
                        throw new PathTooLongException();
                    }
            }
            }
            catch(PathTooLongException)
            {
                MessageBox.Show("The specified path, file name, or both are too long. The fully qualified file name must be less than 100 characters, and the directory name must be less than 150 characters.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //Kur klikohet butoni Reset do fshihen te dhenat qe ka shtuar perdoruesi dhe nese ngjyra e background-it eshte nderruar do te kthehet prap sic ka qene
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtYourFile.Clear();
            txtFilePath.Clear();
            txtSearchedText.Clear();
            txtYourText.Clear();
            txtFrom.Clear();
            txtTo.Clear();
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            BackColor = SystemColors.ActiveCaption;
        }

        //Kur checkBox-it i ndrrohet vlera (Kur ka vleren true teksti tek txtYourFile behet bold, kurse kur e ka vleren false kthehet serisht sic ka qene)
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBox1.Checked == true)
            {
                txtYourFile.Font = new Font(txtYourFile.Font, FontStyle.Bold);
            }
            else
            {
                txtYourFile.Font = new Font(txtYourFile.Font, FontStyle.Regular);
            }
        }

        //Kur checkBox-it i ndrrohet vlera (Kur ka vleren true teksti tek txtYourFile behet italic, kurse kur e ka vleren false kthehet serisht sic ka qene)
        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {
                txtYourFile.Font = new Font(txtYourFile.Font, FontStyle.Italic);
            }
            else
            {
                txtYourFile.Font = new Font(txtYourFile.Font, FontStyle.Regular);
            }
        }

        //Kur checkBox-it i ndrrohet vlera (Kur ka vleren true teksti tek txtYourFile behet bold dhe italic, kurse kur e ka vleren false kthehet serisht sic ka qene)
        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked == true)
            {
                txtYourFile.Font = new Font(txtYourFile.Font, FontStyle.Italic | FontStyle.Bold);
            }
            else
            {
                txtYourFile.Font = new Font(txtYourFile.Font, FontStyle.Regular);
            }
        }

        //Kur klikohet butoni Background Color do hapet nje ColorDialog qe i mundeson shfryzuesit te nderroj ngjyren e Background-it te formes sipas deshires
        private void btnBackground_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            cd.ShowDialog();
            BackColor = cd.Color;
        }

        //Kur klikohet butoni Browse do te hapet nje FolderBrowserDialog qe i mundeson shfryzuesit te shfletoj ne folders dhe do t'i shfaqet path i folderit te perzgjedhur
        private void btnBrowseFolders_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show(fbd.SelectedPath);
            }

        }
    }
}
