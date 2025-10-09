// Include the namespaces (code libraries) you need below.
using Raylib_cs;
using System;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{
    public class Game
    {
        float offsetX = -960;


        int min = 0;
        int max = 800;

        int rainArraySize = 200;
        int[] rainXValue = new int[200];
        int[] rainYValue = new int[200];

        int rainXPosition = Random.Integer(0, 400);
        int rainYPosition = Random.Integer(0, 100);

        Color rain = new Color(105, 255, 255, 20);

        void DrawRaindrop()
        {
            Draw.LineSize = 0;
            Draw.FillColor = rain;
            Draw.Square(rainXPosition, rainYPosition, 5);
        }

        public void Setup()
        {
            //I need to make an array for the Rain Drop 'X' coordinates, the Y coord should be constantly be '0' and I need to find a way to make them fall down the screen.
            //Changed plans so Y is also random, thus staggering the raindrops.
            for (int i = 0; i < rainArraySize; i++)
            {
                rainXValue[i] = Random.Integer(0, 400);
                rainYValue[i] = Random.Integer(0, 100);
            }

            //I want this game to be a sidescrolling type diarama of a rainy day
            Window.SetSize(400, 400);
            Window.SetTitle("Bertrand Sam, Assignment 2; Rainy Day");
            Window.TargetFPS = 60;
        }
        public void Update()
        {
            Color skyBackground = new Color(60, 80, 130);
            Window.ClearBackground(color: skyBackground);

            //offsetX can be set to -960, to move left or right, make two loops; one when Left Click=move left and vice versa
            //I want to made random coords for falling raindrops here across all of the background screen.
            //Randomly generated if possible:
            //int count = 0;
            //float[] xRainCoords = new float[count];
            //float[] yRainCoords = new float[count];
            //xRainCoods[i] = Random.Float(0, 400);
            //yRainCoods[i] = Random.Float(0, 400); maybe using these kinds of equations inside of a "for" loop?

            //Ground color Differentials
            Color background = new Color(50, 110, 25);
            Draw.FillColor = background;
            Draw.LineSize = 0;
            Draw.Rectangle(-960, 320, 1920, 100);

            Color midground = new Color(65, 130, 40);
            Draw.FillColor = midground;
            Draw.LineSize = 0;
            Draw.Rectangle(-960, 340, 1920, 100);

            Color foreground = new Color(80, 150, 55);
            Draw.FillColor = foreground;
            Draw.LineSize = 0;
            Draw.Rectangle(-960, 360, 1920, 100);

            //Sky Color Differentials
            Color midSkyColor = new Color(65, 90, 145);
            Draw.FillColor = midSkyColor;
            Draw.LineSize = 0;
            Draw.Rectangle(-960, 0, 1920, 100);

            Color foreSkyColor = new Color(70, 100, 160);
            Draw.FillColor = foreSkyColor;
            Draw.LineSize = 0;
            Draw.Rectangle(-960, -45, 1920, 100);

            //Drawing the DARKER clouds first
            Color darkestCloud = new Color(50, 25, 50);
            Draw.FillColor = darkestCloud;
            Draw.LineSize = 0;
            Draw.Circle(offsetX + 860, 70, 30);
            Draw.Circle(offsetX + 920, 60, 40);
            Draw.Circle(offsetX + 980, 70, 30);
            Draw.Circle(offsetX + 1020, 85, 15);
            Draw.Rectangle(offsetX + 860, 80, 160, 20);

            Draw.Circle(offsetX + 1015, 105, 30);
            Draw.Circle(offsetX + 1075, 95, 40);
            Draw.Circle(offsetX + 1135, 105, 30);
            Draw.Circle(offsetX + 1175, 120, 15);
            Draw.Rectangle(offsetX + 1015, 115, 160, 20);

            Draw.Circle(offsetX + 615, 110, 30);
            Draw.Circle(offsetX + 675, 100, 40);
            Draw.Circle(offsetX + 735, 110, 30);
            Draw.Circle(offsetX + 775, 125, 15);
            Draw.Rectangle(offsetX + 615, 120, 160, 20);

            //next darkest clouds;
            Color darkCloud = new Color(100, 70, 100);
            Draw.FillColor = darkCloud;
            Draw.LineSize = 0;
            Draw.Circle(offsetX + 960, 90, 30);
            Draw.Circle(offsetX + 1020, 80, 40);
            Draw.Circle(offsetX + 1080, 90, 30);
            Draw.Circle(offsetX + 1120, 105, 15);
            Draw.Rectangle(offsetX + 960, 100, 160, 20);

            Draw.Circle(offsetX + 680, 70, 30);
            Draw.Circle(offsetX + 740, 60, 40);
            Draw.Circle(offsetX + 800, 70, 30);
            Draw.Circle(offsetX + 840, 85, 15);
            Draw.Rectangle(offsetX + 680, 80, 160, 20);

            Draw.Circle(offsetX + 280, 90, 30);
            Draw.Circle(offsetX + 340, 80, 40);
            Draw.Circle(offsetX + 400, 90, 30);
            Draw.Circle(offsetX + 440, 105, 15);
            Draw.Rectangle(offsetX + 280, 100, 160, 20);

            //now drawing the lightest clouds:
            Color cloud = new Color(255, 255, 255);
            //small cloud
            Draw.FillColor = cloud;
            Draw.LineSize = 0;
            Draw.Circle(offsetX + 1000, 120, 10);
            Draw.Circle(offsetX + 1020, 115, 15);
            Draw.Circle(offsetX + 1040, 120, 10);
            Draw.Rectangle(offsetX + 1000, 120, 40, 10);

            //bigger cloud
            Draw.FillColor = cloud;
            Draw.LineSize = 0;
            Draw.Circle(offsetX + 1160, 120, 30);
            Draw.Circle(offsetX + 1220, 110, 40);
            Draw.Circle(offsetX + 1280, 120, 30);
            Draw.Circle(offsetX + 1320, 135, 15);
            Draw.Rectangle(offsetX + 1160, 130, 160, 20);

            Draw.Circle(offsetX + 460, 120, 30);
            Draw.Circle(offsetX + 520, 110, 40);
            Draw.Circle(offsetX + 580, 120, 30);
            Draw.Circle(offsetX + 620, 135, 15);
            Draw.Rectangle(offsetX + 460, 130, 160, 20);

            Draw.Circle(offsetX + 800, 120, 10);
            Draw.Circle(offsetX + 820, 115, 15);
            Draw.Circle(offsetX + 840, 120, 10);
            Draw.Rectangle(offsetX + 800, 120, 40, 10);

            Draw.Circle(offsetX + 850, 90, 10);
            Draw.Circle(offsetX + 870, 85, 15);
            Draw.Circle(offsetX + 890, 90, 10);
            Draw.Rectangle(offsetX + 850, 90, 40, 10);

            Draw.Circle(offsetX + -800, 70, 10);
            Draw.Circle(offsetX + -820, 65, 15);
            Draw.Circle(offsetX + -840, 70, 10);
            Draw.Rectangle(offsetX + -800, 70, 40, 10);

            Draw.Circle(offsetX + 250, 40, 10);
            Draw.Circle(offsetX + 270, 35, 15);
            Draw.Circle(offsetX + 290, 40, 10);
            Draw.Rectangle(offsetX + 250, 40, 40, 10);

            Draw.Circle(offsetX + 180, 60, 10);
            Draw.Circle(offsetX + 200, 55, 15);
            Draw.Circle(offsetX + 220, 60, 10);
            Draw.Rectangle(offsetX + 180, 60, 40, 10);

            //now we need to be able to move the screen
            //I want to make a loop where when LEFT MOUSE BUTTON is held down, the screen will begin to pan to the left
            //and when the RIGHT BUTTON is held down, it pans over to the right. The maximum left that the 400x400 window
            //can go should be (x = -960), and the maximum should be (x = 1520)

            DrawRaindrop();
            MoveRaindrop();

            if (Input.IsMouseButtonDown(MouseInput.Left))
            {
                if (offsetX == -960)
                {

                }
                else if (offsetX > -960)
                {
                    offsetX--;
                }
                else
                {

                }
            }

            if (Input.IsMouseButtonDown(MouseInput.Right))
            {
                if (offsetX == 1520)
                {

                }
                else if (offsetX < 1520)
                {
                    offsetX++;

                }
                else
                {

                }
            }

            // simplifying the 'Drawing' of Raindrops
            void MoveRaindrop()
            {
                Vector2 rainSpeed = new Vector2(0, 60);

                //this should let the raindrops return from the bottom of the screen to the top again.
                //if (rainYValue[].Y > Window.Height + 5)
                //{
                   // rainYValue[].Y = -5;
                //}

                //code didnt work so I had to axe the majority of it to get the project in on time :C
            }

        }
    }

}
