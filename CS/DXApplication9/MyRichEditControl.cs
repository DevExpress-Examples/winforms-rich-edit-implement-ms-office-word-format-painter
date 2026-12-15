using DevExpress.Office.Internal.Rendering.Primitives;
using DevExpress.Portable.Input;
using DevExpress.XtraRichEdit;
using DevExpress.XtraRichEdit.Internal;
using DevExpress.XtraRichEdit.Layout;
using DevExpress.XtraRichEdit.Mouse;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;

namespace DXApplication9
{
    public class MyRichEditControl : RichEditControl
    {
        protected override InnerRichEditControl CreateInnerControl()
        {
            return new MyInnerControl(this);
        }

        // Fields...
        private bool _FormatCalculatorEnabled;
        [DefaultValue(false)]
        public bool FormatCalculatorEnabled
        {
            get { return _FormatCalculatorEnabled; }
            set
            {
                _FormatCalculatorEnabled = value;
            }
        }
        
    }

    public class MyInnerControl : InnerRichEditControl
    {
        public MyInnerControl(IInnerRichEditControlOwner owner)
            : base(owner)
        {
        }


        protected override DevExpress.XtraRichEdit.Mouse.MouseCursorCalculator CreateMouseCursorCalculator()
        {
            return new MyMouseCursorCalculator(ActiveView);
        }
    }
    public class MyMouseCursorCalculator : MouseCursorCalculator
    {
        public MyMouseCursorCalculator(RichEditView view)
            : base(view)
        {
            
        }

        public override IPortableCursor Calculate(RichEditHitTestResultCore hitTestResult, RenderPoint physicalPoint)
        {

            if ((View.Control as MyRichEditControl).FormatCalculatorEnabled)
                return DevExpress.XtraRichEdit.Utils.RichEditCursors.Hand;

            return base.Calculate(hitTestResult, physicalPoint);
        }
    }

}
