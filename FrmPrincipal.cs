namespace pryMartinezAppVenta
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        //Variables globales
        DateTime vFecha = DateTime.Now;
        string vProducto;
        int vCantidad;
        int vPrecio;

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void cmdCancelar_Click(object sender, EventArgs e)
        {

        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            //inicializar las variables 
            vFecha = DateTime.Now;
            vProducto = "";
            vCantidad = 0;
            vPrecio = 0;


            //cargar el combo producto
            cboProducto.Items.Add("Gabinete");
            cboProducto.Items.Add("CPU");
            cboProducto.Items.Add("RAM");

            //deshabilitar los controles
            nudCantidad.Enabled = false;
            mtbPrecio.Enabled = false;
            cmdRegistar.Enabled = false;
        }

        private void cmdRegistar_Click(object sender, EventArgs e)
        {
            vFecha = dtpFecha.Value;
            vProducto = cboProducto.Text;
            vCantidad = Convert.ToInt32(nudCantidad.Value);
            vPrecio = Convert.ToInt32(mtbPrecio.Text);

            //mostrar resultados
            lblResultado.Text =
                vFecha + " " + vProducto;
            
            //falta agregar mas datos 

        }

        private void nudCantidad_ValueChanged(object sender, EventArgs e)
        {
            if (nudCantidad.Value > 0)
            {
                mtbPrecio.Enabled = true;
            }
            else
                mtbPrecio.Enabled = false;
        }

        private void cboProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboProducto. Text != "")
            {
                nudCantidad.Enabled = true;

            }
            else
            {
                nudCantidad.Enabled = false;
            }
                 
        }
        
        
    }
}
