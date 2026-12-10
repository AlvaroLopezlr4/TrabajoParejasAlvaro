namespace DeteccionMovimiento
{
    public partial class MainPage : ContentPage
    {
        private bool detectando = false;
        private int contadorAgitaciones = 0;
        private DateTime ultimaAgitacion = DateTime.MinValue;

        private const double UMBRAL_MODERADO = 1.3;
        private const double UMBRAL_BRUSCO = 1.8;
        private const double UMBRAL_AGITACION = 2.2;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnBotonDeteccionClicked(object sender, EventArgs e)
        {
            if (!Accelerometer.Default.IsSupported)
            {
                await DisplayAlertAsync("Error", "El acelerómetro no está disponible en este dispositivo.", "OK");
                return;
            }
            if (!detectando)
            {
                IniciarDeteccion();
            }
            else
            {
                DetenerDeteccion();
            }
        }
        private void IniciarDeteccion()
        {
            Accelerometer.Default.ReadingChanged += Accelerometer_ReadingChanged;
            Accelerometer.Default.Start(SensorSpeed.UI);

            detectando = true;
            BtnDeteccion.Text = "Detener Detección";
            BtnDeteccion.BackgroundColor = Colors.OrangeRed;
            LblEstado.Text = "Detectando...";
        }

        private void DetenerDeteccion()
        {

            Accelerometer.Default.Stop();
            Accelerometer.Default.ReadingChanged -= Accelerometer_ReadingChanged;

            detectando = false;
            BtnDeteccion.Text = "Iniciar Detección";
            BtnDeteccion.BackgroundColor = Colors.Green;
            LblEstado.Text = "Detección detenida.";
            CirculoEstado.Color = Colors.Yellow;
        }

        private void Accelerometer_ReadingChanged(object sender, AccelerometerChangedEventArgs e)
        {
            var datos = e.Reading.Acceleration;
            double magnitud = Math.Sqrt(datos.X * datos.X + datos.Y * datos.Y + datos.Z * datos.Z);

            MainThread.BeginInvokeOnMainThread(() =>
            {
                ActualizarInterfaz(datos.X, datos.Y, datos.Z, magnitud);
            });
        }
        private void ActualizarInterfaz(double x, double y, double z, double magnitud)
        {
            LblX.Text = $"X: {x:F2}";
            LblY.Text = $"Y: {y:F2}";
            LblZ.Text = $"Z: {z:F2}";
            LblMagintud.Text = $"Magnitud: {magnitud:F2}";

            if (magnitud > UMBRAL_BRUSCO)
            {
                CirculoEstado.Color = Colors.Red;
                LblEstado.Text = "Movimiento brusco detectado!";

            }
            else if (magnitud > UMBRAL_MODERADO)
            {
                CirculoEstado.Color = Colors.Orange;
                LblEstado.Text = "Movimiento moderado detectado.";
            }
            else
            {
                CirculoEstado.Color = Colors.Green;
                LblEstado.Text = "Movimiento suave.";
            }

            if (magnitud > UMBRAL_AGITACION && (DateTime.Now - ultimaAgitacion).TotalMicroseconds > 500)
            {
                contadorAgitaciones++;
                ultimaAgitacion = DateTime.Now;
                LblAgitaciones.Text = $"Agitaciones: {contadorAgitaciones}";
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            if (detectando)
            {
                DetenerDeteccion();
            }

        }
    }
}
