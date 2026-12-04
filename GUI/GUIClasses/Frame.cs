using Boid_Simulator.Utility;
using Microsoft.Xna.Framework;
using System;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Boid_Simulator.GUI
{

    public class Frame : UIElement
    {

        public Frame(string name, Vector2 screenPosition) : base(screenPosition, name) //Look, you can switch around the order and it still makes sense!
        {
            this.ScreenPosition = screenPosition;
            this.Name = name;
            GeneralUtil.DeferredCollectionManager<UIElement>.BookAdd(ListOfUIElements, this);
        }
    }
}
