
using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows.Forms;



namespace Otel_Otomasyonu
{
    public partial class Form1 : Form
    {


        public Form2 fr2 = new Form2();
        public Form1()
        {
            InitializeComponent();
            fr2.fr1 = this;
        }

        SqlConnection baglanti = new SqlConnection(
     "Data Source=FULLÝNDÝR-CO\\MSSQLSERVER01;Initial Catalog=OtelOtomasyonu;Integrated Security=True;TrustServerCertificate=True");
        public void RoomCheck()
        {
            //Oda durumu
            int sayi = 101;
            foreach (Control btn in Controls)
            {
                if (btn is Button)
                {
                    if (btn.Name != "Form2Btn" && btn.Name != "AddBtn")
                    {
                        btn.BackColor = Color.White;
                        btn.Text = "ODA-" + sayi.ToString();
                        sayi++;
                    }
                }
            }

            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from odabilgilari", baglanti);
            SqlDataReader rdr = komut.ExecuteReader();


            RoomsCombo.Items.Clear();       // ekleme ComboBox
            fr2.EditRoomsCombo.Items.Clear(); // düzenleme ComboBox
            while (rdr.Read())
            {
                foreach (Control oda in Controls)
                {

                    if (oda is Button)
                    {

                        if (rdr["oda"].ToString() == oda.Text && rdr["odadurumu"].ToString() == "BOÞ")
                        {
                            //MessageBox.Show($"Oda: {oda} - Durum: [{rdr["odadurumu"]}]");
                            oda.BackColor = Color.Green;
                            RoomsCombo.Items.Add(rdr["oda"].ToString());
                            fr2.EditRoomsCombo.Items.Add(rdr["oda"].ToString());
                        }

                        if (rdr["oda"].ToString() == oda.Text && rdr["odadurumu"].ToString() == "DOLU")
                        {
                            //MessageBox.Show($"Oda: {oda} - Durum: [{rdr["odadurumu"]}]");
                            oda.BackColor = Color.Red;
                        }

                    }



                }

            }

            baglanti.Close();




        }

        private void Form1_Load(object sender, EventArgs e)
        {

            RoomCheck();



            foreach (Control ChangeColor in Controls)

            {

                if (ChangeColor is Button)
                {


                    ChangeColor.Click += ChangeColor_Click;


                }

            }
            //RoomCheck();
        }

        private void ChangeColor_Click(object? sender, EventArgs e)
        {
            Button b = sender as Button;
            if (b.BackColor == Color.Red)
            {
                DialogResult answer = MessageBox.Show("Odadan çýkýþ Yapýlsýn mý", "Çýkýþ", MessageBoxButtons.YesNo, MessageBoxIcon.Question);




                if (answer == DialogResult.Yes)
                {

                    baglanti.Open();
                    SqlCommand komut = new SqlCommand("delete from kayýtbilgileri where oda='" + b.Text + "'", baglanti);
                    komut.ExecuteNonQuery();

                    SqlCommand komut2 = new SqlCommand("update odabilgilari set odadurumu='BOÞ' where oda='" + b.Text + "'    ", baglanti);
                    komut2.ExecuteNonQuery();

                    baglanti.Close();

                    MessageBox.Show("Oda Çýkýþý Yapýldý");
                    RoomCheck();
                }
            }

        }

        private void RoomsCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("Select * from odabilgilari where oda='" + RoomsCombo.SelectedItem + "'", baglanti);
            SqlDataReader rdr = komut.ExecuteReader();
            while (rdr.Read())
            {
                FloorTxt.Text = rdr["kat"].ToString();
                BedsTxt.Text = rdr["yataksayisi"].ToString();
                BathTxt.Text = rdr["banyosayisi"].ToString();
                FrontTxt.Text = rdr["cephe"].ToString();
                dailyPriceTxt.Text = rdr["günlükücret"].ToString();
            }

            baglanti.Close();


        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("insert into kayýtbilgileri(ad,soyad,adres,telefon,email,oda,kat,gelistarihi,cýkýstarihi,gun,gunlukucret,tutar,odemeturu,aciklama)" +
                "values('" + Nametxt.Text + "','" + Surnametxt.Text + "','" + Addresstxt.Text + "','" + Phonetxt.Text + "','" + Emailtxt.Text + "','" + RoomsCombo.Text + "','" + FloorTxt.Text + "','" + EntranceDate.Text + "','" + ExitDate.Text + "','" + Daytxt.Text + "','" + dailyPriceTxt.Text + "','" + PriceTxt.Text + "','" + billTypeCombo.Text + "','" + CaptionText.Text + "')", baglanti);
            komut.ExecuteNonQuery();
            SqlCommand komut1 = new SqlCommand("update odabilgilari set odadurumu='DOLU' where oda='" + RoomsCombo.SelectedItem + "'", baglanti);
            komut1.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Kayýt Eklendi");
            RoomsCombo.Text = "";
            billTypeCombo.Text = "";
            RoomCheck();

            for (int i = 0; i < groupBox1.Controls.Count; i++)
            {

                if (groupBox1.Controls[i] is TextBox)
                {
                    groupBox1.Controls[i].Text = "";
                }
            }

        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            fr2.ShowDialog();
        }

        private void ExitDate_ValueChanged(object sender, EventArgs e)
        {
            TimeSpan day = new TimeSpan();
            day = DateTime.Parse(ExitDate.Text) - DateTime.Parse(EntranceDate.Text);
            Daytxt.Text = day.TotalDays.ToString();

            PriceTxt.Text = (Double.Parse(Daytxt.Text) * Double.Parse(dailyPriceTxt.Text)).ToString();
        }

       
    }
}
