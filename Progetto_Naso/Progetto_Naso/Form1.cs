using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace Progetto_Naso
{
    public partial class Form1 : Form
    {
        // Stringa di connessione unica
        public string cS = "Data Source=10.50.32.116;Initial Catalog = 2iot-VFA;Persist Security Info=True;User ID = vfa; Password=vfa;Encrypt=False";

        // Classe Proprietario unica
        public class Proprietario
        {
            public int Id;
            public string Nome;
            public string Cognome;
            public string citta;
            public string e_mail;

            // Metodo ToString per far apparire Nome e Cognome nella ComboBox automaticamente
            public override string ToString() => Nome + " " + Cognome;
        }

        List<Proprietario> ListPers = new List<Proprietario>();

        public Form1()
        {
            InitializeComponent();
            // Collegamento manuale degli eventi (necessario se non fatto da Designer)
            button2.Click += button2_Click;

            // Gestione evento pulsante AggiornaProp (controllo per evitare crash se il nome differisce)
            if (this.AggiornaProp != null)
                this.AggiornaProp.Click += AggiornaProp_Click;
            else if (this.Controls.ContainsKey("AggiornaProp_Click_1")) // Caso nome alternativo
                this.Click += AggiornaProp_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CaricaProprietari();
        }

        /// <summary>
        /// Metodo unico per caricare i proprietari dal database nella ComboBox
        /// </summary>
        private void CaricaProprietari()
        {
            try
            {
                ListPers.Clear();
                comboBox1.Items.Clear();

                using (var conn = new SqlConnection(cS))
                {
                    conn.Open();
                    string query = "SELECT Id, Nome, Cognome, citta, e_mail FROM Proprietario";
                    var cmd = new SqlCommand(query, conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Proprietario p = new Proprietario();
                            p.Id = reader.GetInt32(0);
                            p.Nome = reader.GetString(1);
                            p.Cognome = reader.GetString(2);
                            p.citta = reader.IsDBNull(3) ? "" : reader.GetString(3);
                            p.e_mail = reader.IsDBNull(4) ? "" : reader.GetString(4).Trim();
                            ListPers.Add(p);
                        }
                    }
                }

                foreach (var item in ListPers)
                {
                    // Aggiungiamo l'oggetto intero: ToString() gestirà la visualizzazione
                    comboBox1.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Errore durante il caricamento: " + ex.Message);
            }
        }

        // Funzione per il pulsante Aggiorna
        private void AggiornaProp_Click(object sender, EventArgs e)
        {
            CaricaProprietari();
            MessageBox.Show("Lista proprietari aggiornata!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex < 0) return;
            var selected = (Proprietario)comboBox1.SelectedItem;

            using (var conn = new SqlConnection(cS))
            {
                conn.Open();

                // 1. Caricamento Dati Sensori (Include Nome Macchina)
                string queryDati = @"
                    SELECT 
                        Dati.Data_e_Ora, 
                        Macchina.Nome AS [Nome Macchina], 
                        Macchina.note, 
                        Sensore.Sensori, 
                        Dati.Dato 
                    FROM Dati 
                    INNER JOIN Sensore ON Dati.IdSensore = Sensore.Id_Sensore 
                    INNER JOIN Macchina ON Dati.IdMacchina = Macchina.Id
                    INNER JOIN AbbMacchinaProp ON AbbMacchinaProp.IdMacchina = Dati.IdMacchina 
                    WHERE AbbMacchinaProp.Id_Proprietario = @id";

                using (var cmd1 = new SqlCommand(queryDati, conn))
                {
                    cmd1.Parameters.AddWithValue("@id", selected.Id);
                    DataTable dt1 = new DataTable();
                    dt1.Load(cmd1.ExecuteReader());
                    dataGridView1.DataSource = dt1;
                }

                // 2. Caricamento Macchine (Include Nome Macchina)
                string queryMacchine = @"
                    SELECT 
                        Macchina.Nome,
                        Macchina.note, 
                        Macchina.Data_Creazione 
                    FROM Macchina 
                    INNER JOIN AbbMacchinaProp ON Macchina.Id = AbbMacchinaProp.IdMacchina 
                    WHERE AbbMacchinaProp.Id_Proprietario = @id";

                using (var cmd2 = new SqlCommand(queryMacchine, conn))
                {
                    cmd2.Parameters.AddWithValue("@id", selected.Id);
                    DataTable dt2 = new DataTable();
                    dt2.Load(cmd2.ExecuteReader());
                    dataGridView2.DataSource = dt2;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormProprietari formProp = new FormProprietari();
            formProp.ShowDialog();
            CaricaProprietari(); // Ricarica dopo chiusura form proprietari
        }

        private void Macchine_Click(object sender, EventArgs e)
        {
            AggiungiMacchina formMacchina = new AggiungiMacchina();
            formMacchina.ShowDialog();
            // Aggiorna le tabelle se un proprietario è selezionato
            if (comboBox1.SelectedIndex >= 0) comboBox1_SelectedIndexChanged(null, null);
        }
    }
}