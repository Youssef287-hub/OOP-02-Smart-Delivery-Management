using System.Diagnostics.Metrics;
using System.Numerics;
using System.Reflection;
using System.Threading.Channels;
using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment__7_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 : Theoretical Questions
            #region Question 1
            //a.)class is a blueprint of an object and object is an instance of a class,struct is a value type and class is a reference type,struct can not be inherited but class can be inherited,struct can not have default constructor but class can have default constructor,it is a value type and class is a reference type,struct can not have destructor but class can have destructor.
            //b.)Classes are better than structs for large applications because:
            //Reference type: Classes are shared by reference, so all parts of the program work on the same object.Structs are copied each time, so changes can be lost.
            //Better performance for big objects: Passing a class copies only a small reference.Passing a large struct copies all its data.
            //Inheritance and polymorphism: Classes support them(like Shipment → StandardShipment). Structs cannot inherit.
            //Easier to maintain: Classes behave predictably with complex objects that change over time.
            //Structs are only best for small, simple, immutable data .
            #endregion

            #region Question 2
            //a) Parent class: Shipment
            //b) Child class: ExpressShipment
            //c) Inherited members: ExpressShipment inherits the TrackingCode property from Shipment.So it has both TrackingCode(inherited) and its own ExtraFee.
            //d) Why inheritance is better than duplicating code:
            //Reuse: common members like TrackingCode are written once in the parent and shared by all child classes.
            //Easier maintenance: a change or bug fix in the parent applies to every child automatically.
            //Less code and fewer errors: no repeated code that can get out of sync.
            //Logical structure: it shows the "is-a" relationship (an ExpressShipment is a Shipment) and makes adding new types easy.
            #endregion
            #endregion

            #region Part 02 : Practical

            #endregion
        }
    }
}
