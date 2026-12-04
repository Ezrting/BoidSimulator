using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using Boid_Simulator.GUI;
using Boid_Simulator.EntityHandler;

namespace Boid_Simulator
{
    public class Shape
    {
        public static List<Shape> ListOfShapes = new();

        public Line[] Lines;
        public Vector2[] Vertices;
        public float? Radius;
        public Color DrawColour = Color.FloralWhite;
        public float Transparency = 0f;
        public bool IsPhysical { get; set; }
        public Entity Owner;


        public Shape(Line[] lines)
        {
            this.Lines = lines;
            Init();
        }
        public Shape(Vector2[] Positions)
        {
            CreateLines(Positions);
            Init();
        }
        public Shape(float radius)
        {
            this.Radius = radius;
            Init();
        }
        public Shape()
        {
            Init();
        }
        public void Init()
        {
            ListOfShapes.Add(this);
        }
        public static bool PointInShape(Vector2 Point, Shape ShapeToCheck)
        {
            if (ShapeToCheck == null) return false;
            int IntersectionsCount = 0;
            foreach (Line line in ShapeToCheck.Lines)
            {
                Line.FindIntersection(line, new Line(Point, Point + new Vector2(10000, 0)), out Vector2? Intersection); // Find intersects with this horizontal line pointing forward
                if (Intersection != null)
                {
                    IntersectionsCount++;
                }
            }
            //Odd number of intersections means point in inside shape, even means outside.
            return IntersectionsCount % 2 == 1;
        }
        public void CreateLines(Vector2[] Positions)
        {
            if (Positions.Length < 3) throw new ArgumentException("Shape needs at least 3 points to form");
            Vertices = Positions;
            var newLines = new Line[Positions.Length]; //Create a new temporary array as if it this field accessed while the array is being created, it will create an error
            for (int i = 0; i < Positions.Length; i++)
            {
                newLines[i] = new(Positions[i], (i == Positions.Length - 1) ? Positions[0] : Positions[i + 1], this);
            }
            Lines = newLines;
            string PositionsString = "Created wonderful shape, Positions: ";
            for (int i = 0; i < Positions.Length; i++)
            {
                PositionsString += Positions[i];
            }
            // TextBox.StateByTextBox(PositionsString, new Vector2(10,30), "Blah");
        }
        public static bool CheckIfPointInShape(Vector2 Point, Shape ShapeToCheck)
        {
            return false;
        }
    }
    public class ShapeScaffold //Holds a list of 1 to-be-shape.
    {
        public Vector2[] Composition = new Vector2[] { new Vector2(-0.5f, -0.5f), new Vector2(0.5f, -0.5f), new Vector2(0, 1f) };
        public Color ShapeColour = Color.Blue;
        public bool IsPrimary = false;
        //한국어를 말하지 않아요...
        public ShapeScaffold(Vector2[] composition)
        {
            this.Composition = new Vector2[] { new Vector2(-0.5f, -0.5f), new Vector2(0.5f, -0.5f), new Vector2(0, 1f) };
        }
        
    }

    public class ShapeLayout //This is a dictionary that holds a list of ShapeLayout().
    {
        public ShapeScaffold[] ShapeContents;


         
    }
    public static class ShapeLayoutData //This is a dictionary that holds a list of ShapeLayout().
    {
        public static Dictionary<string, ShapeLayout> Data = new()
        {
            ["Basic Boid"] = new ShapeLayout()
            {
                ShapeContents = new[]
                {
                    new ShapeScaffold( new Vector2[] { new Vector2(-0.5f, -0.5f), new Vector2(0.5f, -0.5f), new Vector2(0, 1f) } ){IsPrimary = true},
                }
            }
        };


    }
}
