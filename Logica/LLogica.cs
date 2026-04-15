using System.Drawing;
using System.Security.Cryptography;

namespace Logica
{
    public class LLogica
    {
        //Aqui se conjuntan los métodos utilizados en esta clase, para que otras clases puedan utilizarlos
        public void metodoLogica(Panel panelPrincipal, Control.ControlCollection Controls, Label labelInicio, Label labelTurnoActual, Label cantidadSano, Label cantidadInfectado, Label cantidadRecuperado, Label cantidadMuerto)
        {
            crearMatriz(panelPrincipal, Controls, labelInicio, labelTurnoActual, cantidadSano, cantidadInfectado, cantidadRecuperado, cantidadMuerto);
        }
        //Método que crea la matriz y llama a la función para realizar el ajuste
        private void crearMatriz(Panel panelPrincipal, Control.ControlCollection Controls, Label labelInicio, Label turnoActual, Label cantidadSano, Label cantidadInfectado, Label cantidadRecuperado, Label cantidadMuerto)
        {
            //Linea de codigo para cargar el panel con la cuadricula
            Panel[,] panels = new Panel[50, 50];
            //Posiciones iniciales
            int posx = 0;
            int posy = 0;
            //Ciclo para crear la matriz
            for (int i = 0; i < 50; i++)
            {
                for (int j = 0; j < 50; j++)
                {
                    //Se crea la matriz de paneles
                    panels[i, j] = new Panel();
                    //Asigna el tamaño a cada panel de la matriz
                    panels[i, j].Size = new Size(14, 14);
                    //Se asigna la posicion a cada panel de la matriz
                    panels[i, j].Location = new Point(posx, posy);
                    //Se asigna el color verde inicial a todos los paneles de la matriz
                    panels[i, j].BackColor = Color.Lime;
                    //Cursor de mano para interactur con el panel
                    panels[i, j].Cursor = Cursors.Hand;
                    //Se añade el panel actual al forms
                    Controls.Add(panels[i, j]);
                    //Aumenta la posicion en x para el siguiente ciclo
                    posx += 15;
                    //Se añade el panel como hijo del panel principal
                    panelPrincipal.Controls.Add(panels[i, j]);

                    //funcion lambda para infectar a la primer persona
                    panels[i, j].Click += (sender, e) =>
                    {
                        var p = (Panel)sender;
                        p.BackColor = Color.Red;
                        for (int x = 0; x < 50; x++)
                        {
                            for (int y = 0; y < 50; y++)
                            {
                                panels[x, y].Cursor = Cursors.Default;
                                panels[x, y].Enabled = false;
                            }
                        }
                        labelInicio.Visible = false;
                        //Inicio del ajuste
                        ajuste(panels, turnoActual, labelInicio, cantidadSano, cantidadInfectado, cantidadRecuperado, cantidadMuerto);
                    };
                }
                posx = 0;
                posy += 15;
            }
        }

        //Ajuste
        private void ajuste(Panel[,] panels, Label turnoActual, Label labelInicio, Label cantidadSano, Label cantidadInfectado, Label cantidadRecuperado, Label cantidadMuerto)
        {
            //Timer principal
            var timer = new System.Windows.Forms.Timer();
            //Objeto de clase random para generar numeros aleatorios
            var random = new System.Random();
            //Variable donde guardamos numeros aleatorios
            int rng;
            //Bandera donde se guarda el estado del simulador (0: La simulacion termino, 1: La simulación aun esta corriendo)
            int flag = 1;
            //Matriz donde se guardan las transiciones de cada ronda antes de ser aplicados 
            int[,] estadoPanel = new int[50, 50];
            //Contadores para mantener cuantas personas hay en cada estado (0: Sano, 1: Infectado, 2: Recuperado, 3: Muerto)
            int contSano = 0, contInfectado = 0, contRecuperado = 0, contMuerto = 0;
            //Asignación de todas las personas a estado sano
            for (int i = 0; i<50; i++)
            {
                for (int j = 0; j<50; j++)
                {
                    estadoPanel[i, j] = 0;
                }
            }
            
            //Intervalo de 0.1 segundos por cada turno
            timer.Interval = 100;
            //Función lambda de el timer, aquí va toda la lógica de como se infecta, cura o muera cada persona en cada turno
            timer.Tick += (sender, e) =>
            {
                //Loop principal, decide que transicion de estado realiza cada persona
                for (int x = 0; x<50; x++)
                {
                    for (int y = 0; y<50; y++)
                    {
                        //Infección a pacientes sanos, 50% de probabilidad de infectarse, verificando si esta en una esquina o lado para evitar errores en la matriz
                        if (panels[x,y].BackColor == Color.Lime)
                        {

                            if (x == 0 && y == 0)
                            {
                                if (panels[x + 1, y].BackColor == Color.Red || panels[x, y + 1].BackColor == Color.Red)
                                {
                                    rng = random.Next(1, 3);
                                    if (rng == 1 )
                                    {
                                        estadoPanel[x, y] = 1;
                                    }
                                }
                            }
                            else if (y == 0 && x != 49 && x != 0)
                            {
                                if (panels[x + 1, y].BackColor == Color.Red || panels[x - 1, y].BackColor == Color.Red || panels[x, y + 1].BackColor == Color.Red)
                                {
                                    rng = random.Next(1, 3);
                                    if (rng == 1)
                                    {
                                        estadoPanel[x, y] = 1;
                                    }
                                }
                            }
                            else if (y == 0 && x == 49)
                            {
                                if (panels[x - 1, y].BackColor == Color.Red || panels[x, y + 1].BackColor == Color.Red)
                                {
                                    rng = random.Next(1, 3);
                                    if (rng == 1)
                                    {
                                        estadoPanel[x, y] = 1;
                                    }
                                }
                            }
                            else if (x == 49 && y != 0 && y != 49)
                            {
                                if (panels[x - 1, y].BackColor == Color.Red || panels[x, y + 1].BackColor == Color.Red || panels[x, y - 1].BackColor == Color.Red)
                                {
                                    rng = random.Next(1, 3);
                                    if (rng == 1)
                                    {
                                        estadoPanel[x, y] = 1;
                                    }
                                }
                            }
                            else if (x == 49 && y == 49)
                            {
                                if (panels[x - 1, y].BackColor == Color.Red || panels[x, y - 1].BackColor == Color.Red)
                                {
                                    rng = random.Next(1, 3);
                                    if (rng == 1)
                                    {
                                        estadoPanel[x, y] = 1;
                                    }
                                }
                            }
                            else if (y == 49 && x != 0 && x != 49)
                            {
                                if (panels[x, y - 1].BackColor == Color.Red || panels[x + 1, y].BackColor == Color.Red || panels[x - 1, y].BackColor == Color.Red)
                                {
                                    rng = random.Next(1, 3);
                                    if (rng == 1)
                                    {
                                        estadoPanel[x, y] = 1;
                                    }
                                }
                            }
                            else if (x == 0 && y == 49)
                            {
                                if (panels[x, y - 1].BackColor == Color.Red || panels[x + 1, y].BackColor == Color.Red)
                                {
                                    rng = random.Next(1, 3);
                                    if (rng == 1)
                                    {
                                        estadoPanel[x, y] = 1;
                                    }
                                }
                            }
                            else if (x == 0 && y!= 0 && y!= 49)
                            {
                                if (panels[x + 1, y].BackColor == Color.Red || panels[x, y + 1].BackColor == Color.Red || panels[x, y - 1].BackColor == Color.Red)
                                {
                                    rng = random.Next(1, 3);
                                    if (rng == 1)
                                    {
                                        estadoPanel[x, y] = 1;
                                    }
                                }
                            }
                            else
                            {
                                //Infección a pacientes sanos que no se encuentren en alguna esquina o lado de la matriz
                                if (panels[x+1, y].BackColor == Color.Red || panels[x - 1, y].BackColor == Color.Red || panels[x, y + 1].BackColor == Color.Red || panels[x, y-1].BackColor == Color.Red)
                                {
                                    rng = random.Next(1, 3);
                                    if (rng == 1)
                                    {
                                        estadoPanel[x, y] = 1;
                                    }
                                }
                            }
                        }
                        //Infección a pacientes Recuperados, 20% de probabilidad de infectarese (esquina o lado)
                        if (panels[x, y].BackColor == Color.Cyan)
                        {
                            if (x == 0 && y == 0)
                            {
                                if (panels[x + 1, y].BackColor == Color.Red || panels[x, y + 1].BackColor == Color.Red)
                                {
                                    rng = random.Next(1, 6);
                                    if (rng == 1)
                                    {
                                        estadoPanel[x, y] = 1;
                                    }
                                }
                            }
                            else if (y == 0 && x != 49 && x != 0)
                            {
                                if (panels[x + 1, y].BackColor == Color.Red || panels[x - 1, y].BackColor == Color.Red || panels[x, y + 1].BackColor == Color.Red)
                                {
                                    rng = random.Next(1, 6);
                                    if (rng == 1)
                                    {
                                        estadoPanel[x, y] = 1;
                                    }
                                }
                            }
                            else if (y == 0 && x == 49)
                            {
                                if (panels[x - 1, y].BackColor == Color.Red || panels[x, y + 1].BackColor == Color.Red)
                                {
                                    rng = random.Next(1, 6);
                                    if (rng == 1)
                                    {
                                        estadoPanel[x, y] = 1;
                                    }
                                }
                            }
                            else if (x == 49 && y != 0 && y != 49)
                            {
                                if (panels[x - 1, y].BackColor == Color.Red || panels[x, y + 1].BackColor == Color.Red || panels[x, y - 1].BackColor == Color.Red)
                                {
                                    rng = random.Next(1, 6);
                                    if (rng == 1)
                                    {
                                        estadoPanel[x, y] = 1;
                                    }
                                }
                            }
                            else if (x == 49 && y == 49)
                            {
                                if (panels[x - 1, y].BackColor == Color.Red || panels[x, y - 1].BackColor == Color.Red)
                                {
                                    rng = random.Next(1, 6);
                                    if (rng == 1)
                                    {
                                        estadoPanel[x, y] = 1;
                                    }
                                }
                            }
                            else if (y == 49 && x != 0 && x != 49)
                            {
                                if (panels[x, y - 1].BackColor == Color.Red || panels[x + 1, y].BackColor == Color.Red || panels[x - 1, y].BackColor == Color.Red)
                                {
                                    rng = random.Next(1, 6);
                                    if (rng == 1)
                                    {
                                        estadoPanel[x, y] = 1;
                                    }
                                }
                            }
                            else if (x == 0 && y == 49)
                            {
                                if (panels[x, y - 1].BackColor == Color.Red || panels[x + 1, y].BackColor == Color.Red)
                                {
                                    rng = random.Next(1, 6);
                                    if (rng == 1)
                                    {
                                        estadoPanel[x, y] = 1;
                                    }
                                }
                            }
                            else if (x == 0 && y != 0 && y != 49)
                            {
                                if (panels[x + 1, y].BackColor == Color.Red || panels[x, y + 1].BackColor == Color.Red || panels[x, y - 1].BackColor == Color.Red)
                                {
                                    rng = random.Next(1, 6);
                                    if (rng == 1)
                                    {
                                        estadoPanel[x, y] = 1;
                                    }
                                }
                            }
                            else
                            {
                                //Infección a pacientes Recuperados, 20% de probabilidad de infectarese (cuando la persona no está en una esquina o lado)
                                if (panels[x + 1, y].BackColor == Color.Red || panels[x - 1, y].BackColor == Color.Red || panels[x, y + 1].BackColor == Color.Red || panels[x, y - 1].BackColor == Color.Red)
                                {
                                    rng = random.Next(1, 6);
                                    if (rng == 1)
                                    {
                                        estadoPanel[x, y] = 1;
                                    }
                                }
                            }
                        }
                        //Cura del infectado (30% de probabilidad) o Muerte del infectado (10% de probabilidad)
                        if (panels[x,y].BackColor == Color.Red)
                        {
                            rng = random.Next(1,11);
                            if(rng == 1 || rng == 3 || rng == 5)
                            {
                                estadoPanel[x, y] = 2;
                            }
                            if (rng == 10)
                            {
                                estadoPanel[x, y] = 3;
                            }
                        }
                    }
                }

                //Se asigna el color correspondiente a cada recuadro segun la transicion hecha, también se cuenta la cantidad de personas en cada estado 
                for (int x = 0; x<50; x++)
                {
                    for (int y = 0; y<50; y++)
                    {
                        if (estadoPanel[x,y] == 1)
                        {
                            panels[x,y].BackColor = Color.Red;
                            contInfectado++;
                        }
                        if (estadoPanel[x,y] == 2)
                        {
                            panels[x,y].BackColor = Color.Cyan;
                            contRecuperado++;
                        }
                        if (estadoPanel[x,y] == 3)
                        {
                            panels[x,y].BackColor= Color.FromArgb(64,64,64);
                            contMuerto++;
                        }
                        if (estadoPanel[x,y] == 0)
                        {
                            contSano++;
                        }
                    }
                }
                
                //Se asigna el nuevo valor de la cantidad total de personas en cada estado
                cantidadSano.Text = Convert.ToString(contSano);
                cantidadInfectado.Text = Convert.ToString(contInfectado);
                cantidadRecuperado.Text = Convert.ToString(contRecuperado);
                cantidadMuerto.Text = Convert.ToString(contMuerto);

                //Reinicia los contadores
                contSano = 0;
                contInfectado = 0;
                contRecuperado = 0;
                contMuerto = 0;

                //Verifica si hay personas infectadas
                for (int x = 0; x<50; x++)
                {
                    for (int y = 0; y<50; y++)
                    {
                        if (panels[x,y].BackColor == Color.Red)
                        {
                            flag = 0;
                        }
                    }
                }
                //Si no hay personas infectadas termina la simulación
                if (flag == 1)
                {
                    timer.Stop();
                    labelInicio.Text = "Fin de la simulación";
                    labelInicio.Visible = true;

                }
                flag = 1;
                //Contador de turnos
                turnoActual.Text = (Convert.ToString(Convert.ToInt16(turnoActual.Text) + 1));
            };
            timer.Start();
        }
    }
}
