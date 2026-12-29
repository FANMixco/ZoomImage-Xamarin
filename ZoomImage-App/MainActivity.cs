using Android.Content;
using Android.OS;
using Android.Util;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.App;
using AndroidX.AppCompat.Widget;
using Com.Jsibbold.Zoomage;

namespace ZoomImage_App
{
    [Android.App.Activity(Label = "@string/app_name", Theme = "@style/AppTheme", MainLauncher = true, Exported = true)]
    public partial class MainActivity : AppCompatActivity, View.IOnClickListener, CompoundButton.IOnCheckedChangeListener
    {
        private ZoomageView demoView;
        private View optionsView;
        private AlertDialog optionsDialog;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_main);
            demoView = FindViewById<ZoomageView>(Resource.Id.demoView);
            demoView.ScaleChange += (_, e) => Title = $"Zoomage {e.ScaleFactor:0.00}×";
            demoView.DoubleTap += (_, e) => Log.Debug("Zoomage", $"Double tap, zoom enabled = {e.ZoomEnabled}");
            PrepareOptions();
        }

        public override bool OnCreateOptionsMenu(IMenu menu)
        {
            MenuInflater.Inflate(Resource.Menu.options_menu, menu);
            return true;
        }

        public override bool OnOptionsItemSelected(IMenuItem item)
        {
            if (item.ItemId != Resource.Id.options_menu) return base.OnOptionsItemSelected(item);
            if (!optionsDialog.IsShowing)
            {
                optionsDialog.Show();
            }
            return true;
        }

        private void PrepareOptions()
        {
            optionsView = LayoutInflater.Inflate(Resource.Layout.zoomage_options, null);
            SetSwitch(Resource.Id.zoomable, demoView.Zoomable);
            SetSwitch(Resource.Id.translatable, demoView.Translatable);
            SetSwitch(Resource.Id.animateOnReset, demoView.AnimateOnReset);
            SetSwitch(Resource.Id.autoCenter, demoView.AutoCenter);
            SetSwitch(Resource.Id.restrictBounds, demoView.RestrictBounds);
            optionsView.FindViewById(Resource.Id.reset).SetOnClickListener(this);
            optionsView.FindViewById(Resource.Id.autoReset).SetOnClickListener(this);

            optionsDialog = new AlertDialog.Builder(this).SetTitle("Zoomage Options")
                    .SetView(optionsView)
                    .SetPositiveButton("Close", OnClickOK)
                    .Create();
        }

        private void OnClickOK(object sender, DialogClickEventArgs e)
        {

        }

        private void SetSwitch(int id, bool state = false)
        {
            SwitchCompat switchView = optionsView.FindViewById<SwitchCompat>(id);
            switchView.SetOnCheckedChangeListener(this);
            switchView.Checked = state;
        }
        public void OnClick(View v)
        {
            if (v.Id == Resource.Id.reset)
            {
                demoView.Reset();
            }
            else
            {
                ShowResetOptions();
            }
        }

        private void ShowResetOptions()
        {
            string[] options = new string[] { "Under", "Over", "Always", "Never" };

            AlertDialog.Builder builder = new AlertDialog.Builder(this);

            builder.SetItems(options, new AlertDialogClick(demoView));

            builder.Create().Show();
        }

        public void OnCheckedChanged(CompoundButton buttonView, bool isChecked)
        {
            int id = buttonView.Id;
            if (id == Resource.Id.zoomable) demoView.Zoomable = isChecked;
            else if (id == Resource.Id.translatable) demoView.Translatable = isChecked;
            else if (id == Resource.Id.restrictBounds) demoView.RestrictBounds = isChecked;
            else if (id == Resource.Id.animateOnReset) demoView.AnimateOnReset = isChecked;
            else if (id == Resource.Id.autoCenter) demoView.AutoCenter = isChecked;
        }
    }
}
