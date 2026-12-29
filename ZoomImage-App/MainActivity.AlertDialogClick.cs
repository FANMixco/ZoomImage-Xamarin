using Android.Content;
using Com.Jsibbold.Zoomage;


namespace ZoomImage_App
{
    public partial class MainActivity
    {
        public class AlertDialogClick : Java.Lang.Object, IDialogInterfaceOnClickListener
        {
            private readonly ZoomageView demoView;

            public AlertDialogClick(ZoomageView demoView) {
                this.demoView = demoView;
            }

            public void OnClick(IDialogInterface dialog, int which)
            {
                demoView.AutoResetMode = which;
            }

        }
    }
}
