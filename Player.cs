using Boid_Simulator.Graphics;
using Boid_Simulator.GUI;
using Boid_Simulator.EntityHandler;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

namespace Boid_Simulator
{
    public class Input()
    {
        public string KeyString; 
        public bool Pressed;
        public double TimeSinceLastInput;
        public double? Value;//Usable for things like mouse wheel scrolling, or other inputs that have a value associated with them.

    }
    
    public class Player
    {
        public GameIns ControlledGame;
        public Entity ControlledCharacter;
        public static Keys[] CurrentlyPressedKeys = Array.Empty<Keys>();
        public static List<Input> InputStates = new();
        
        public Player(GameIns controlledGame)
        {
            this.ControlledGame = controlledGame;
        }
        static public string[] OrganiseFrameInputs()
        {
            static void RegisterInputState(string key)
            {
                if (InputStates.Find(x => x.KeyString == key) == null) // Check if InputStates already has an entry for this key. if not, do below
                {
                    Input NewInput = new()
                    {
                        KeyString = key,
                        Pressed = true,
                        TimeSinceLastInput = 0
                    };
                    InputStates.Add(NewInput);
                }
            }
            KeyboardState keyboardState = Keyboard.GetState();
            MouseState mouseState = Mouse.GetState();
         
            
            Keys[] PressedKeysThisFrame = keyboardState.GetPressedKeys();
            List<string> PressedKeyStringsThisFrame = [ .. PressedKeysThisFrame.Select(K => K.ToString())]; // Converted into string array
            if (mouseState.LeftButton == ButtonState.Pressed)
            {
                RegisterInputState("MouseLeft");
                PressedKeyStringsThisFrame.Add("MouseLeft");
                //TO DO: ADD TO PressedKeyStringsThisFrame
            }

            CurrentlyPressedKeys = PressedKeysThisFrame;
            foreach (Keys key in PressedKeysThisFrame)
            {
                RegisterInputState(key.ToString());
               
            }

            //NOW:: Check which inputs were released
            List<string> ReleasedKeysThisFrame = new();
            foreach (Input input in InputStates)
            {
                if (!PressedKeyStringsThisFrame.Contains(input.KeyString) )//if not currently held anymore)
                {
                    if (input.Pressed == true)
                    {
                        input.Pressed = false;
                        ReleasedKeysThisFrame.Add(input.KeyString);
                    }
                }
            }
            return [.. ReleasedKeysThisFrame];
        } 
        static public void Update(GameTime gameTime, Player plr)
        {
            double DeltaTime = gameTime.TotalGameTime.TotalSeconds;
            KeyboardState keyboardState = Keyboard.GetState();
            MouseState mouseState = Mouse.GetState();
            string[] ReleasedInputs = OrganiseFrameInputs();


            if (plr.ControlledCharacter == null)
            {
                if (ReleasedInputs.Contains("MouseLeft"))
                {
                    List<UIElement> ElementsTouched = new();
                    foreach (UIElement element in UIElement.ListOfUIElements)
                    {
                        if (element.BoxShape != null && Shape.PointInShape(mouseState.Position.ToVector2(), element.BoxShape))
                        {
                            ElementsTouched.Add(element);


                        }
                    }
                    // Sort once before iterating / selecting to avoid modifying the collection while enumerating it.
                    ElementsTouched.Sort((a, b) => a.LayerIndex.CompareTo(b.LayerIndex));
                    // The last item is the highest
                    if (ElementsTouched.Count >= 1)
                    {
                        UIElement TriggeredElement = ElementsTouched[ElementsTouched.Count - 1];
                        if (TriggeredElement is TextBox textBox)
                        {
                        }
                    }
                   
                }
                
               
                
                if (keyboardState.IsKeyDown(Keys.M))
                {
                    Visualiser.Zoom *= 0.99f;
                    TextBox.StateByTextBox("Zoom:" + Visualiser.Zoom, new Vector2(1700, 10), "ZoomStater");

                }
                if (keyboardState.IsKeyDown(Keys.N))
                {
                    Visualiser.Zoom *= 1.01f;
                    TextBox.StateByTextBox("Zoom:" + Visualiser.Zoom, new Vector2(1700, 10), "ZoomStater");
                }
                if (keyboardState.IsKeyDown(Keys.W))
                {
                    GameIns.CameraPos.Y -= 5f / Visualiser.Zoom;
                }
                if (keyboardState.IsKeyDown(Keys.A))
                {
                    GameIns.CameraPos.X -= 5f / Visualiser.Zoom;
                }
                if (keyboardState.IsKeyDown(Keys.S))
                {
                    GameIns.CameraPos.Y += 5f / Visualiser.Zoom;
                }
                if (keyboardState.IsKeyDown(Keys.D))
                {
                    GameIns.CameraPos.X += 5f / Visualiser.Zoom;
                }
            }
            else
            {
            }

        }
    }
}
