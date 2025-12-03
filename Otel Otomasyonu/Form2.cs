using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Otel_Otomasyonu
{
    public partial class Form2 : Form
    {

        public Form1 fr1;
        public Form2()
        {
            InitializeComponent();
        }


        SqlConnection baglanti = new SqlConnection(
    "Data Source=FULLİNDİR-CO\\MSSQLSERVER01;Initial Catalog=OtelOtomasyonu;Integrated Security=True;TrustServerCertificate=True");





        private void Rooms()
        {
            foreach (Control item in fr1.Controls)
            {

                if (item is Button)
                {


                    if (item.BackColor == Color.White)
                    {

                        RoomsCombo.Items.Add(item.Text);
                    }

                }
            }
            //fr1.RoomCheck();
        }
        public void Form2_Load(object sender, EventArgs e)
        {
            fr1.RoomCheck();
            Rooms();


        }

        private void EditRoomsCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("Select * from odabilgilari where oda='" + EditRoomsCombo.SelectedItem + "'", baglanti);
            SqlDataReader rdr = komut.ExecuteReader();
            while (rdr.Read())
            {
                EditFloortxt.Text = rdr["kat"].ToString();
                EditBedstxt.Text = rdr["yataksayisi"].ToString();
                EditBathtxt.Text = rdr["banyosayisi"].ToString();
                EditFronttxt.Text = rdr["cephe"].ToString();
                EditDailyPricetxt.Text = rdr["günlükücret"].ToString();
            }

            baglanti.Close();
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("update odabilgilari set kat='" + EditFloortxt.Text + "',yataksayisi='" + EditBedstxt.Text + "',banyosayisi='" + EditBathtxt.Text + "',cephe='" + EditFronttxt.Text + "',günlükücret='" + EditDailyPricetxt.Text + "'where oda='" + EditRoomsCombo.SelectedItem + "'", baglanti);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Oda kaydı düzenlendi");
            for (int i = 0; i < groupBox2.Controls.Count; i++)
            {
                if (groupBox2.Controls[i] is TextBox)
                {
                    groupBox2.Controls[i].Text = "";
                }

            }



            EditRoomsCombo.Text = "";
            EditRoomsCombo.Items.Clear();
            fr1.RoomCheck();



        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("insert into odabilgilari(oda,kat,yataksayisi,banyosayisi,cephe,günlükücret,odadurumu)" +
                "values('" + RoomsCombo.Text + "','" + FloorTxt.Text + "','" + BedsTxt.Text + "','" + BathTxt.Text + "','" + FrontTxt.Text + "','" + DailyPricetxt.Text + "','" + "BOŞ" + "')", baglanti);
            komut.ExecuteNonQuery();

            baglanti.Close();
            MessageBox.Show("Oda kaydı oluşturuldu");
            RoomsCombo.Text = "";
            fr1.RoomsCombo.Text = "";

            //billTypeCombo.Text = "";
            fr1.RoomCheck();
            //Rooms();


            for(int i = 0;i< groupBox1.Controls.Count; i++) 
            {
                if (groupBox1.Controls[i] is TextBox)
                {
                    groupBox1.Controls[i].Text = "";
                }
            
            }
        }

        private void RoomsCombo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
