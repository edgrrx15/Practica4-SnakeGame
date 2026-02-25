using Practica4.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Practica4
{
    public partial class Form1 : Form
    {
        //-- Objetos fijos -----
        Timer temporizadorAnimacion = new Timer();
        Timer timerJuego = new Timer();
        Timer timerEnemiga = new Timer();

        //-- Constantes -----
        const int TAMANO_WIDTH_FORM = 800;
        const int TAMANO_HEIGHT_FORM = 800;
        const int TAMANO_CUADRO = 80;
        const int ENEMIGA_MAX_LARGO = 24;
        //-- Variables para el movimiento -----
        float desplazamiento = 0;
        float velocidadFlote = 0.2f;
        int limiteFlote = 5;
        bool sube = true;
        int direccionEnemigaY = 1;
        int direccionEnemigaX = 0;

        //-- Variables para el juego -----
        Random rnd = new Random();
        bool arriba, abajo, izquierda, derecha;

        //-- Comida -----
        Point posicionComida = new Point(1, 0);
        Image imagenComida;

        //-- Serpiente -----
        float anguloCabeza = 0;
        Image imagenCabeza; //               
        List<Point> segmentosSerpiente = new List<Point>(); // El primer punto es la cabeza, el resto son segmentos del cuerpo

        //-- Serpiente enemiga -----
        float anguloCabezaEnemiga = 0;
        Image imagenCabezaEnemiga;
        List<Point> segmentosSerpienteEnemiga = new List<Point>(); // El primer punto es la cabeza, el resto son segmentos del cuerpo


        //-- Puntuación -----
        int puntuacion = 0;

        public Form1()
        {
            InitializeComponent();
            FormularioConfiguracion();

            imagenComida = Resources.Manzana;
            imagenCabeza = Resources.CabezaSerpiente;
            imagenCabezaEnemiga = Resources.CabezaEnemiga;

            IniciarJuego();
            GenerarComida();

            this.Paint += Form1_Paint;
            this.KeyDown += MovimientoSnake;

            temporizadorAnimacion.Interval = 20;
            temporizadorAnimacion.Tick += TemporizadorAnimacion_Tick;
            temporizadorAnimacion.Start();

            timerJuego.Interval = 150;
            timerJuego.Tick += MoverSerpiente;
            timerJuego.Start();

            timerEnemiga.Interval = 330; // Más lenta que el jugador
            timerEnemiga.Tick += MovimientoSerpienteEnemiga;
            timerEnemiga.Start();
        }

        public void FormularioConfiguracion()
        {
            this.Text = "Snake Game";
            this.ClientSize = new Size(TAMANO_WIDTH_FORM, TAMANO_HEIGHT_FORM);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;
        }

        public void TemporizadorAnimacion_Tick(object sender, EventArgs e)
        {
            if (sube)
            {
                desplazamiento -= velocidadFlote;
                if (desplazamiento <= -limiteFlote)
                    sube = false;
            }
            else
            {
                desplazamiento += velocidadFlote;
                if (desplazamiento >= 0)
                    sube = true;
            }
            this.Invalidate();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // ── Tablero ──────────────────────────────────────────
            Brush verdeOscuro = new SolidBrush(Color.FromArgb(162, 209, 73));
            Brush verdeClaro = new SolidBrush(Color.FromArgb(170, 215, 81));


            for (int x = 0; x < this.ClientSize.Width; x += TAMANO_CUADRO)
            {
                for (int y = 0; y < this.ClientSize.Height; y += TAMANO_CUADRO)
                {
                    int col = x / TAMANO_CUADRO;
                    int fil = y / TAMANO_CUADRO;
                    g.FillRectangle((col + fil) % 2 == 0 ? verdeClaro : verdeOscuro,
                                    x, y, TAMANO_CUADRO, TAMANO_CUADRO);
                }
            }

            // ── Comida ───────────────────────────────────────────
            if (imagenComida != null)
            {
                int margen = 4;
                int tamanoReducido = TAMANO_CUADRO - (margen * 2);
                float escalaSombra = 1 - (Math.Abs(desplazamiento) / 20f);

                using (Brush sombra = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
                {
                    g.FillEllipse(sombra,
                        posicionComida.X + margen + 2,
                        posicionComida.Y + TAMANO_CUADRO - 8,
                        tamanoReducido * escalaSombra,
                        5);
                }

                g.DrawImage(imagenComida,
                    posicionComida.X + margen,
                    posicionComida.Y + margen + desplazamiento,
                    tamanoReducido,
                    tamanoReducido);
            }

            // ── Cuerpo de la serpiente ────────────────────────────
            for (int i = 1; i < segmentosSerpiente.Count; i++)
            {
                Point seg = segmentosSerpiente[i];

                // Colores alternos de Google (Verde oscuro y verde medio)
                Color colorCuerpo = (i % 2 == 0)
                    ? Color.FromArgb(47, 171, 44) // Verde oscuro
                    : Color.FromArgb(255, 132, 255, 132); // Verde un poco más claro

                using (Brush cuerpoBrush = new SolidBrush(colorCuerpo))
                {
                    g.FillRectangle(cuerpoBrush, seg.X, seg.Y, TAMANO_CUADRO, TAMANO_CUADRO);

                }
            }


            // ── Serpiente enemiga  ────────────────────────────
            for (int i = 1; i < segmentosSerpienteEnemiga.Count; i++)
            {
                Point seg = segmentosSerpienteEnemiga[i];
                Color colorCuerpoEnemigo = (i % 2 == 0)
                    ? Color.FromArgb(255, 179, 18, 26) // Rojo oscuro
                    : Color.FromArgb(255, 239, 24, 33); // Rojo un poco más claro
                using (Brush cuerpoBrushEnemigo = new SolidBrush(colorCuerpoEnemigo))
                {
                    g.FillRectangle(cuerpoBrushEnemigo, seg.X, seg.Y, TAMANO_CUADRO, TAMANO_CUADRO);
                }
            }

            // ── Cabeza de la serpiente enemiga  ───────────────────────────
            if (imagenCabezaEnemiga != null && segmentosSerpienteEnemiga.Count > 0)
            {
                var estadoOriginal = g.Save();
                Point cabezaEnemiga = segmentosSerpienteEnemiga[0];
                float centroXEnemigo = cabezaEnemiga.X + (TAMANO_CUADRO / 2f);
                float centroYEnemigo = cabezaEnemiga.Y + (TAMANO_CUADRO / 2f);
                g.TranslateTransform(centroXEnemigo, centroYEnemigo);
                g.RotateTransform(anguloCabezaEnemiga);
                g.DrawImage(imagenCabezaEnemiga,
                            -TAMANO_CUADRO / 2f,
                            -TAMANO_CUADRO / 2f,
                            TAMANO_CUADRO,
                            TAMANO_CUADRO);
                g.Restore(estadoOriginal);
            }


            // ── Cabeza (encima de todo) ─────────────────────────── 
            if (imagenCabeza != null && segmentosSerpiente.Count > 0)
            {
                var estadoOriginal = g.Save();
                Point cabeza = segmentosSerpiente[0];
                float centroX = cabeza.X + (TAMANO_CUADRO / 2f);
                float centroY = cabeza.Y + (TAMANO_CUADRO / 2f);

                g.TranslateTransform(centroX, centroY);
                g.RotateTransform(anguloCabeza);
                g.DrawImage(imagenCabeza,
                            -TAMANO_CUADRO / 2f,
                            -TAMANO_CUADRO / 2f,
                            TAMANO_CUADRO,
                            TAMANO_CUADRO);
                g.Restore(estadoOriginal);
            }

            // ── Marcador ─────────────────────────────────────────
            DibujarMarcador(g);
        }

        public void DibujarMarcador(Graphics g)
        {
            string texto = $"Puntuación: {puntuacion}";
            using (Font fuente = new Font("Arial", 14, FontStyle.Bold))
            using (Brush sombra = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
            using (Brush blanco = new SolidBrush(Color.White))
            {
                g.DrawString(texto, fuente, sombra, 11, 11);
                g.DrawString(texto, fuente, blanco, 10, 10);
            }

            string tamano = $"Tamaño: {segmentosSerpiente.Count - 1}";
            using (Font fuente = new Font("Arial", 12))
            using (Brush sombra = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
            using (Brush blanco = new SolidBrush(Color.White))
            {
                g.DrawString(tamano, fuente, sombra, 11, 35);
                g.DrawString(tamano, fuente, blanco, 10, 34);
            }


            // ── Marcador de la Enemiga (Se muestra solo si existe la enemiga) ──
            if (segmentosSerpienteEnemiga.Count > 0)
            {
                // Usamos el Count real para mostrar cuántos segmentos tiene
                string textoEnemigo = $"Serpiente enemiga: {segmentosSerpienteEnemiga.Count}";

                using (Font fuente = new Font("Arial", 12))
                using (Brush sombra = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
                using (Brush blanco = new SolidBrush(Color.White))
                {
                    // Dibujamos un poco más abajo del marcador principal (que está en y=10)
                    g.DrawString(textoEnemigo, fuente, sombra, 11, 56);
                    g.DrawString(textoEnemigo, fuente, blanco, 11, 55);
                }
            }
        }



        public void GenerarComida()
        {
            int columnas = TAMANO_WIDTH_FORM / TAMANO_CUADRO; //Calcula cuántas columnas caben en el formulario
            int filas = TAMANO_HEIGHT_FORM / TAMANO_CUADRO; // Calcula cuántas filas caben en el formulario

            //  Evita que la comida aparezca encima de la serpiente
            Point nueva; //Se inicia nueva posición de la comida, para luego verificar que no esté en la serpiente

            //  Bucle, que genera una nueva posición aleatoria para la comida, y verifica que no esté en la lista de segmentos de la serpiente.
            //  Si está en la serpiente, se genera otra posición hasta encontrar una válida.
            do
            {
                int x = rnd.Next(0, columnas) * TAMANO_CUADRO;
                int y = rnd.Next(0, filas) * TAMANO_CUADRO;
                nueva = new Point(x, y);
            }
            while (segmentosSerpiente.Contains(nueva));
            // el bucle se repetirá hasta que se genere una posición para la comida que no esté ocupada por ningún segmento de la serpiente.

            //Se le asigna la nueva posición a la variable posicionComida, y se llama a Invalidate() para redibujar el formulario con la nueva comida.
            posicionComida = nueva;
            this.Invalidate();
        }

        private void MoverSerpiente(object sender, EventArgs e)
        {
            //1) Primero se verifica si la serpiente tiene segmentos, si no, no se mueve
            if (segmentosSerpiente.Count == 0) return;

            //2) Calculamos la nueva posición de la cabeza según la dirección actual en x , y
            int x = segmentosSerpiente[0].X;
            int y = segmentosSerpiente[0].Y;

            //3) Condiciones para mover la cabeza en la dirección correcta, 
            // y no permitir que se mueva en la dirección opuesta (ejemplo: si va hacia arriba, no puede ir hacia abajo)
            if (arriba) y -= TAMANO_CUADRO;
            else if (abajo) y += TAMANO_CUADRO;
            else if (izquierda) x -= TAMANO_CUADRO;
            else if (derecha) x += TAMANO_CUADRO;

            //4) Insertamos la nueva posición de la cabeza al inicio de la lista de segmentos
            Point nuevaCabeza = new Point(x, y); // Nueva posición de la cabeza del calculo anterior
            segmentosSerpiente.Insert(0, nuevaCabeza); //se agrega nuevo segmento al inicio de la lista, que es la nueva cabeza


            //5)    Verificamos si la nueva cabeza colisiona con la comida, si es así,
            //      se llama a ComerComida() para aumentar la puntuación y generar una nueva comida.
            //      Si no colisiona, se elimina el último segmento de la serpiente para mantener el mismo
            //      tamaño (a menos que haya comido).
            if (nuevaCabeza == posicionComida)
            {
                ComerComida();      // crece: no eliminamos la cola
            }
            else
            {
                segmentosSerpiente.RemoveAt(segmentosSerpiente.Count - 1);
            }

            VerificarColisiones();
            this.Invalidate();
        }

        public void MovimientoSnake(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up:
                case Keys.W:
                    if (!abajo) { arriba = true; abajo = izquierda = derecha = false; anguloCabeza = 0; }
                    break;
                case Keys.Down:
                case Keys.S:
                    if (!arriba) { abajo = true; arriba = izquierda = derecha = false; anguloCabeza = 180; }
                    break;
                case Keys.Left:
                case Keys.A:
                    if (!derecha) { izquierda = true; arriba = abajo = derecha = false; anguloCabeza = 270; }
                    break;
                case Keys.Right:
                case Keys.D:
                    if (!izquierda) { derecha = true; arriba = abajo = izquierda = false; anguloCabeza = 90; }
                    break;
            }
        }

        public void IniciarJuego()
        {
            puntuacion = 0;
            segmentosSerpiente.Clear();
            segmentosSerpienteEnemiga.Clear();


            int x = (TAMANO_WIDTH_FORM / 2 / TAMANO_CUADRO) * TAMANO_CUADRO;
            int y = (TAMANO_HEIGHT_FORM / 2 / TAMANO_CUADRO) * TAMANO_CUADRO;
            segmentosSerpiente.Add(new Point(x, y));

            arriba = abajo = izquierda = false;
            derecha = true;
            anguloCabeza = 90;

            this.Invalidate();
        }

        public void ComerComida()
        {
            puntuacion++;
            GenerarComida();
        }

        public void VerificarColisiones()
        {
            if (segmentosSerpiente.Count == 0) return;
            Point cabeza = segmentosSerpiente[0];

            if (cabeza.Y < 0)
                ColisionSuperior();


            if (cabeza.Y >= TAMANO_HEIGHT_FORM) // Tocó abajo
            {
                ColisionInferior();
                return;
            }
            if (cabeza.X < 0) // Tocó izquierda
            {
                IniciarJuego();
                return;
            }
            if (cabeza.X >= TAMANO_WIDTH_FORM) // Tocó derecha
            {
                ColisionDerecha();
                return;
            }

            //Si se toca asi misma, se pierde el juego
            for (int i = 1; i < segmentosSerpiente.Count; i++)
            {
                if (cabeza == segmentosSerpiente[i])
                {
                    PerderJuego();
                }
            }
        }

        public void PerderJuego()
        {
            timerEnemiga.Stop();
            temporizadorAnimacion.Stop();
            timerJuego.Stop();
            MessageBox.Show($"Te tocaste la cola. Tu puntuación final es: {puntuacion}", "PERDISTE", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        //Si golpea la parte superior del formulario, se le agregan 2 segmentos a la serpiente 
        public void ColisionSuperior()
        {
            // Agregar 2 segmentos
            segmentosSerpiente.Add(segmentosSerpiente[segmentosSerpiente.Count - 1]);
            segmentosSerpiente.Add(segmentosSerpiente[segmentosSerpiente.Count - 1]);

            // Reiniciar todos los segmentos al centro, no solo la cabeza
            int x = (TAMANO_WIDTH_FORM / 2 / TAMANO_CUADRO) * TAMANO_CUADRO;
            int y = (TAMANO_HEIGHT_FORM / 2 / TAMANO_CUADRO) * TAMANO_CUADRO;
            for (int i = 0; i < segmentosSerpiente.Count; i++)
                segmentosSerpiente[i] = new Point(x, y + (i * TAMANO_CUADRO));
        }

        //Si golpea la parte inferior del formulario, se le quitan 2 segmentos a la serpiente (si tiene al menos 1 segmento) y se genera una nueva comida
        public void ColisionInferior()
        {
            if (segmentosSerpiente.Count > 2)
            {
                segmentosSerpiente.RemoveAt(segmentosSerpiente.Count - 1);
                segmentosSerpiente.RemoveAt(segmentosSerpiente.Count - 1);
            }

            //Se pone la serpiente en el centro del formulario
            int x = (TAMANO_WIDTH_FORM / 2 / TAMANO_CUADRO) * TAMANO_CUADRO;
            int y = (TAMANO_HEIGHT_FORM / 2 / TAMANO_CUADRO) * TAMANO_CUADRO;
            for (int i = 0; i < segmentosSerpiente.Count; i++)
                segmentosSerpiente[i] = new Point(x, y - (i * TAMANO_CUADRO));
        }

        //Si golpea la parte derecha del formulario, se genera una serpiente enemiga, que sigue tus movimientos
        public void ColisionDerecha()
        {
            SerpienteEnemiga();
        }
        public void SerpienteEnemiga()
        {
            //Primero, pone tu serpiente en el centro del formulario, y luego genera una nueva serpiente enemiga, que sigue tus movimientos
            int x = (TAMANO_WIDTH_FORM / 2 / TAMANO_CUADRO) * TAMANO_CUADRO;
            int y = (TAMANO_HEIGHT_FORM / 2 / TAMANO_CUADRO) * TAMANO_CUADRO;
            for (int i = 0; i < segmentosSerpiente.Count; i++)
                segmentosSerpiente[i] = new Point(x, y - (i * TAMANO_CUADRO));

            //Genera la serpiente enemiga, que sigue tus movimientos
            segmentosSerpienteEnemiga.Clear();

            // Se genera la serpiente enemiga con 2 segmentos, empezando en la parte inferior derecha del formulario
            int startX = TAMANO_WIDTH_FORM - TAMANO_CUADRO;
            int startY = TAMANO_HEIGHT_FORM - TAMANO_CUADRO;

            for (int i = 0; i < 2; i++)
            {
                segmentosSerpienteEnemiga.Add(new Point(startX, startY - (i * TAMANO_CUADRO)));
            }

            // Se inicializa la dirección de la serpiente enemiga hacia arriba, y el ángulo de su cabeza
            direccionEnemigaX = 0;
            direccionEnemigaY = -1;
            anguloCabezaEnemiga = 180;

        }
        public void MovimientoSerpienteEnemiga(object sender, EventArgs e)
        {

            if (segmentosSerpienteEnemiga.Count == 0) return;
            if (segmentosSerpiente.Count == 0) return;

            Point cabezaEnemiga = segmentosSerpienteEnemiga[0];
            Point cabezaJugador = segmentosSerpiente[0];


            //Se calcula la difrencia de posicion
            int difDireccionX = cabezaJugador.X - cabezaEnemiga.X;
            int difDireccionY = cabezaJugador.Y - cabezaEnemiga.Y;

            //Se determina la dirección a seguir
            int nuevaDireccionX = direccionEnemigaX;
            int nuevaDireccionY = direccionEnemigaY;

            if (Math.Abs(difDireccionX) > Math.Abs(difDireccionY))
            {
                nuevaDireccionX = difDireccionX > 0 ? 1 : -1;
                nuevaDireccionY = 0;
            }
            else
            {
                nuevaDireccionX = 0;
                nuevaDireccionY = difDireccionY > 0 ? 1 : -1;
            }

            //Evitar que gire 180 grados (ejemplo: si va hacia la derecha, no puede ir hacia la izquierda)
            bool giroInvalido = (direccionEnemigaX != 0 && nuevaDireccionX == -direccionEnemigaX) ||
                               (direccionEnemigaY != 0 && nuevaDireccionY == -direccionEnemigaY);

            // Si el giro es inválido, mantener la dirección actual, pero permitir que siga moviéndose en esa dirección
            if (giroInvalido)
            {
                //Si la diferencia en X es mayor, seguir moviéndose horizontalmente, sino seguir moviéndose verticalmente
                if (Math.Abs(difDireccionX) > Math.Abs(difDireccionY))
                {
                    nuevaDireccionX = 0; // Mantener dirección horizontal actual
                    //Condicion ternaria para decidir si seguir moviéndose hacia arriba o hacia abajo, dependiendo de la posición del jugador
                    // el 0 se asigna a nuevaDireccionX para evitar el giro de 180 grados, pero se permite que siga moviéndose en la dirección vertical actual
                    // el 1 o -1 se asigna a nuevaDireccionY para seguir moviéndose hacia arriba o hacia abajo, dependiendo de la posición del jugador
                    nuevaDireccionY = difDireccionY > 0 ? 1 : -1;
                }
                else
                {
                    nuevaDireccionY = 0;
                    nuevaDireccionX = difDireccionX > 0 ? 1 : -1;
                }
            }

            //Aplicar direccion
            direccionEnemigaX = nuevaDireccionX;
            direccionEnemigaY = nuevaDireccionY;

            //Se ajusta el visual de la cabeza enemiga según la dirección
            if (direccionEnemigaX > 0) anguloCabezaEnemiga = 90; // Derecha
            else if (direccionEnemigaX < 0) anguloCabezaEnemiga = 270; // Izquierda
            else if (direccionEnemigaY > 0) anguloCabezaEnemiga = 180; // Abajo
            else if (direccionEnemigaY < 0) anguloCabezaEnemiga = 0; // Arriba

            int nx = cabezaEnemiga.X + (direccionEnemigaX * TAMANO_CUADRO);
            int ny = cabezaEnemiga.Y + (direccionEnemigaY * TAMANO_CUADRO);

            // ── 7. Mover: insertar nueva cabeza y quitar la cola, limitar el movimiento de la serpiente────

            nx = Math.Max(0, Math.Min(nx, TAMANO_WIDTH_FORM - TAMANO_CUADRO));
            ny = Math.Max(0, Math.Min(ny, TAMANO_HEIGHT_FORM - TAMANO_CUADRO));
            segmentosSerpienteEnemiga.Insert(0, new Point(nx, ny));
            segmentosSerpienteEnemiga.RemoveAt(segmentosSerpienteEnemiga.Count - 1);

            VerificarAutoColisionEnemiga();
            VerificarColisionEnemigaVsJugador();
            this.Invalidate();

        }
        public void VerificarAutoColisionEnemiga()
        {
            if (segmentosSerpienteEnemiga.Count < 2) return;

            Point cabezaEnemiga = segmentosSerpienteEnemiga[0];

            for (int i = 1; i < segmentosSerpienteEnemiga.Count; i++)
            {
                if (cabezaEnemiga == segmentosSerpienteEnemiga[i])
                {
                    // Quitar 2 segmentos del final (o los que haya disponibles)
                    int aQuitar = Math.Min(2, segmentosSerpienteEnemiga.Count - 1);
                    for (int q = 0; q < aQuitar; q++)
                        segmentosSerpienteEnemiga.RemoveAt(segmentosSerpienteEnemiga.Count - 1);

                    puntuacion++; // El jugador gana 1 punto

                    // Si la enemiga quedó sin cuerpo, desaparece
                    if (segmentosSerpienteEnemiga.Count <= 1)
                    {
                        segmentosSerpienteEnemiga.Clear();
                        timerEnemiga.Stop();
                    }
                    return;
                }
            }
        }
        // Todas las formas en que la enemiga puede tocar al jugador
        public void VerificarColisionEnemigaVsJugador()
        {
            if (segmentosSerpienteEnemiga.Count == 0) return;
            if (segmentosSerpiente.Count == 0) return;

            Point cabezaEnemiga = segmentosSerpienteEnemiga[0];
            Point cabezaJugador = segmentosSerpiente[0];

            // ── Caso 1: cabeza enemiga vs cabeza jugador → game over directo ──
            if (cabezaEnemiga == cabezaJugador)
            {
                PerderJuego("¡La serpiente enemiga te ha atrapado!");
                return;
            }

            // ── Caso 2: cabeza enemiga vs cuerpo del jugador ──
            for (int i = 1; i < segmentosSerpiente.Count; i++)
            {
                if (cabezaEnemiga == segmentosSerpiente[i])
                {
                    segmentosSerpiente.RemoveAt(i); // jugador pierde 1 segmento
                    CrecerEnemiga();                // enemiga crece 1

                    if (segmentosSerpiente.Count <= 1)
                        PerderJuego("¡La serpiente enemiga te ha atrapado!");
                    return;
                }
            }

            // ── Caso 3: cuerpo enemiga vs cabeza del jugador ──
            for (int i = 1; i < segmentosSerpienteEnemiga.Count; i++)
            {
                if (segmentosSerpienteEnemiga[i] == cabezaJugador)
                {
                    // Jugador pierde el último segmento de su cola
                    if (segmentosSerpiente.Count > 1)
                        segmentosSerpiente.RemoveAt(segmentosSerpiente.Count - 1);

                    CrecerEnemiga(); // enemiga crece 1

                    if (segmentosSerpiente.Count <= 1)
                        PerderJuego("¡La serpiente enemiga te ha atrapado!");
                    return;
                }
            }

            // ── Caso 4: cuerpo enemiga vs cuerpo del jugador ──
            for (int i = 1; i < segmentosSerpienteEnemiga.Count; i++)
            {
                for (int j = 1; j < segmentosSerpiente.Count; j++)
                {
                    if (segmentosSerpienteEnemiga[i] == segmentosSerpiente[j])
                    {
                        segmentosSerpiente.RemoveAt(j); // jugador pierde 1 segmento
                        CrecerEnemiga();                // enemiga crece 1

                        if (segmentosSerpiente.Count <= 1)
                            PerderJuego("¡La serpiente enemiga te ha atrapado!");
                        return;
                    }
                }
            }
        }

        // Hace crecer a la enemiga 1 segmento (respetando el límite máximo)
        private void CrecerEnemiga()
        {
            if (segmentosSerpienteEnemiga.Count < ENEMIGA_MAX_LARGO)
                segmentosSerpienteEnemiga.Add(
                    segmentosSerpienteEnemiga[segmentosSerpienteEnemiga.Count - 1]);
        }

        public void PerderJuego(string motivo)
        {
            timerEnemiga.Stop();
            temporizadorAnimacion.Stop();
            timerJuego.Stop();
            MessageBox.Show(
                $"{motivo}\n\nTu puntuación final es: {puntuacion}",
                "PERDISTE",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            this.Close();
        }
    }
}