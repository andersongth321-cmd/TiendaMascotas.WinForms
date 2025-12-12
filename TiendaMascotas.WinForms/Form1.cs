using System.Diagnostics.Eventing.Reader;

namespace TiendaMascotas.WinForms
{
    public partial class Form1 : Form
    {
        private Conexion mConexion;
        public Form1()
        {
            InitializeComponent();
            mConexion = new Conexion();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.SuspendLayout();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string result = "";
            MySqlDataReader MySqlDataReader = null;
            string consulta = "selec * from usuarios";
            if (mConexion getConexinon() = null);   
            {
                MySqlComand MySqlComand = new MySqlComand (consulta);
                MySqlComand.Connection = mConexion.getConexion();
                MySqlDataReader = MySqlCommand .ExecuteReader(MySqlComand);

                while (MySqlDataReader.Read () )
                {
                    result = MySqlDataReader.GetString ("");


           
        }
            else
                {
                    MessageBox.Show("Error al conectar");
                }
}
