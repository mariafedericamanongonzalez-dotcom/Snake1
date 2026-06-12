using System;
using System.ComponentModel;
using System.Threading;

class Snake // Declarando variables estáticas 
{
    static int width = 20; // Configura el ancho del tablero de juego
    static int height = 20; // Configura la altura del tablero de juego
    static int score = 0; // Inicializa la puntuación del juego
    static bool gameOver = false; // Variable para controlar el estado del juego
    static Random random = new Random(); // Objeto para generar posiciones aleatorias para la fruta

    static int SerpienteX; // Posición X de la cabeza de la serpiente
    static int serpienteY; // Posición Y de la cabeza de la serpiente
    static int frutaX; // Posición X de la fruta
    static int frutaY; // Posición Y de la fruta
    static int[] colaX = new int[100];
    static int[] colaY = new int[100];
    static int colaLongitud = 0; // Longitud de la cola de la serpiente
    static int Velocidad = 10; // Velocidad del juego (menor es más rápido)
    static int direccion = 0; // Dirección de movimiento de la serpiente (0: arriba, 1: derecha, 2: abajo, 3: izquierda)

    static void Main() // Método principal del programa
    {
        Console.Title = " Snake Game 1.0";// Establece el título de la ventana de la consola
        Console.CursorVisible = false; // Oculta el cursor en la consola

        InitializeGame(); // Inicializa el juego

      aa  while (!gameOver)// Bucle principal del juegoDDDDDDSSSSSSDaaaaaaaaaaaaaaaaDD
        {
            if (Console.KeyAvailable) // Verifica si hay una tecla presionada
            {
                HandleKeypress(Console.ReadKey(true).Key); // Maneja la entrada del usuario
            }

            MoveSnake(); // Mueve la serpiente en la dirección actual

            if (CheckCollision()) // Verifica si la serpiente colisiona consigo misma
            {
                gameOver = true;// Si hay colisión, termina el juego
            }

            Draw(); // Dibuja el estado actual del juego en la consola
            Thread.Sleep(1000 / Velocidad); // Controla la velocidad del juego
        }

        Console.SetCursorPosition(width / 2 - 5, height / 2); // Posiciona el cursor en el centro
        Console.WriteLine("Game over! Tu puntaje es de: " + score + ".");// Muestra el mensaje de fin de juego con la puntuación final
        Console.WriteLine("");// Agrega una línea en blanco para mejorar la legibilidad
    }

    static void InitializeGame() // Método para inicializar el juego
    {
        SerpienteX = width / 2; // Posiciona la cabeza de la serpiente en el centro
        serpienteY = height / 2;

        frutaX = random.Next(1, width - 1);// Posiciona la fruta en una ubicación aleatoria dentro del tablero
        frutaY = random.Next(1, height - 1);// Asegura que la fruta no aparezca en los bordes

        score = 0; // Reinicia la puntuación
        direccion = 1; // Comenzamos moviéndonos a la derecha para que coincida con tus controles
    }

    static void Draw()// Método para dibujar el estado actual del juego en la consola
    {
        Console.Clear();// Limpia la consola para redibujar el juego

        // Pared superior
        for (int i = 0; i < width + 2; i++)// Ajustado para cubrir los bordes laterales correctamente
        {
            Console.Write("#");// Dibuja la pared superior del juego
        }
        Console.WriteLine();// Salto de línea después de dibujar la pared superior

        for (int i = 0; i < height; i++)// Dibuja las filas del juego
        {
            for (int j = 0; j < width + 2; j++) // Ajustado para cubrir los bordes laterales correctamente
            {
                if (j == 0 || j == width + 1)// Dibuja las paredes laterales del juego
                {
                    Console.Write("#");// Dibuja la pared lateral del juego
                }
                // Ajustamos las coordenadas restando 1 por el desfase del borde '#'
                else if (i == serpienteY && (j - 1) == SerpienteX)// Dibuja la cabeza de la serpiente
                {
                    Console.Write("0");// Dibuja la cabeza de la serpiente con un '0' para diferenciarla de la cola
                }
                else if (i == frutaY && (j - 1) == frutaX)// Dibuja la fruta en su posición actual
                {
                    Console.Write("F");// Dibuja la fruta con una 'F' para diferenciarla de la serpiente
                }
                else
                {
                    bool tailBit = false;// Variable para verificar si la posición actual corresponde a un segmento de la cola de la serpiente
                    for (int k = 0; k < colaLongitud; k++)
                    {
                        if (colaX[k] == (j - 1) && colaY[k] == i)// Verifica si la posición actual corresponde a un segmento de la cola de la serpiente
                        {
                            tailBit = true;
                            break;
                        }
                    }

                    if (tailBit)// Verifica si la posición actual corresponde a un segmento de la cola de la serpiente
                    {
                        Console.Write("o");// Dibuja un segmento de la cola de la serpiente
                    }
                    else
                    {
                        Console.Write(" ");// Dibuja un espacio vacío si no hay nada que dibujar en esa posición
                    }
                }
            }
            Console.WriteLine();// Salto de línea después de dibujar cada fila del juego
        }

        // Pared inferior
        for (int i = 0; i < width + 2; i++)// Ajustado para cubrir los bordes laterales correctamente
        {
            Console.Write("#");
        }
        Console.WriteLine();// Salto de línea después de dibujar la pared inferior
        Console.WriteLine("Score: {0}", score);// Muestra la puntuación actual del juego debajo del tablero
    }

    static void HandleKeypress(ConsoleKey key)
    {
        switch (key)
        {
            case ConsoleKey.W:
            case ConsoleKey.UpArrow:
                if (direccion != 2) { direccion = 0; }
                break;
            case ConsoleKey.D:
            case ConsoleKey.RightArrow:
                if (direccion != 3) { direccion = 1; }
                break;
            case ConsoleKey.S:
            case ConsoleKey.DownArrow:
                if (direccion != 0) { direccion = 2; }// Evita que la serpiente se mueva en la dirección opuesta directamente, lo que causaría una colisión inmediata
                break;
            case ConsoleKey.A:
            case ConsoleKey.LeftArrow:
                if (direccion != 1) { direccion = 3; }// Evita que la serpiente se mueva en la dirección opuesta directamente, lo que causaría una colisión inmediata
                break;// Agregado para permitir salir del juegaa
            case ConsoleKey.Escape:// Agregado para permitir salir del juego
                gameOver = true;// Establece gameOver en true para salir del juego
                break;// Permite salir del juego presionando la tecla Escape
        }
    }

    static void MoveSnake() // Corregido el nombre y removida la excepción
    {
        // Guardamos las posiciones previas para que la cola siga el rastro correctamente
        int prevX = SerpienteX;// Guardamos la posición actual de la cabeza de la serpiente antes de actualizarla
        int prevY = serpienteY;
        int prev2X, prev2Y;//

        for (int i = 0; i < colaLongitud; i++)
        {
            prev2X = colaX[i];// Guardamos la posición actual del segmento de la cola antes de actualizarlo
            prev2Y = colaY[i];
            colaX[i] = prevX;// Actualiza la posición de cada segmento de la cola para seguir a la cabeza
            colaY[i] = prevY;
            prevX = prev2X;//
            prevY = prev2Y;// Actualiza la posición de cada segmento de la cola para seguir a la cabeza
        }

        // Mover la cabeza de la serpiente dependiento de la dirección
        switch (direccion)
        {
            case 0: // Arriba
                serpienteY--;
                break;
            case 1: // Derecha
                SerpienteX++;
                break;
            case 2: // Abajo
                serpienteY++;
                break;
            case 3: // Izquierda
                SerpienteX--;
                break;
        }

        // Verificar colisión con los bordes del juego
        if (SerpienteX < 0 || SerpienteX >= width || serpienteY < 0 || serpienteY >= height)// Verifica si la cabeza de la serpiente colisiona con los bordes del juego
        {
            gameOver = true;// Si la serpiente colisiona con los bordes del juego, termina el juego
        }

        // Verificar si come la fruta
        if (SerpienteX == frutaX && serpienteY == frutaY)// Si la cabeza de la serpiente está en la misma posición que la fruta
        {
            score += 10;// Incrementa la puntuación cada vez que la serpiente come una fruta
            colaLongitud++;// Incrementa la longitud de la cola cada vez que la serpiente come una fruta
            frutaX = random.Next(1, width - 1);// Posiciona la fruta en una ubicación aleatoria dentro del tablero
            frutaY = random.Next(1, height - 1);// Asegura que la fruta no aparezca en los bordes
        }
    }

    static bool CheckCollision()// Método para verificar si la serpiente colisiona consigo misma
    {
        for (int i = 0; i < colaLongitud; i++)// Recorre la cola de la serpiente para verificar colisiones
        {
            if (colaX[i] == SerpienteX && colaY[i] == serpienteY)// Verifica si la cabeza de la serpiente colisiona con cualquier parte de su cola
            {
                return true;// Si la cabeza de la serpiente colisiona con cualquier parte de su cola, retorna true
            }
        }
        return false;// Verifica si la cabeza de la serpiente colisiona con su cola
    }
}