using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ConsoleApp1
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            //XYZ point1 = uidoc.Selection.PickPoint();
            //XYZ point2 = uidoc.Selection.PickPoint();
            //XYZ point3 = uidoc.Selection.PickPoint();
            //StringBuilder sb = new StringBuilder();
            //sb.AppendLine(point1.ToString());
            //sb.AppendLine(point2.ToString());
            //sb.AppendLine(point3.ToString());
            //MessageBox.Show("Da lua chon cac diem: \n" + sb.ToString());

            //IList<Reference> references = uidoc.Selection.PickObjects(ObjectType.Edge);
            //MessageBox.Show("Da chon " + references.Count.ToString() + " canh");

            IList<Autodesk.Revit.DB.Reference> references = uidoc.Selection.PickObjects(ObjectType.Face);
            MessageBox.Show("Da chon " + references.Count.ToString() + " mat");
            return Result.Succeeded;
        }
    }
}
