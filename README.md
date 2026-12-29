# ZoomImage-Xamarin

Version 1.4.0-preview.1 binds the [Zoomage fork](https://github.com/FANMixco/zoomage)
for .NET 11 Android 37 with a minimum Android API of 24. It preserves the
Com.Jsibbold.Zoomage namespace and the original XML view name.
The original [Zoomage](https://github.com/jsibbold/zoomage) is by Jeffrey Sibbold.

## Build locally

With the .NET 11 Android workload installed, run the following from the repository root.

    dotnet build ZoomImage-Xamarin.sln -c Debug
    dotnet pack ZoomImage-Xamarin/ZoomImage-Xamarin.csproj -c Release

Add ZoomImage-Xamarin/bin/Release as a local NuGet source and select the preview
package. The new AAR is included. Do not reference a second copy in the app.
The archived 1.3.1 AAR is excluded from the build.

To refresh the Java code, build :zoomage:assembleRelease in the fork and copy
zoomage/build/outputs/aar/zoomage-release.aar to
ZoomImage-Xamarin/Jars/zoomage-1.4.0-preview.1.aar before packing.
Update the AAR filename and package version together for a new release.

## Gesture events

    var image = FindViewById<Com.Jsibbold.Zoomage.ZoomageView>(Resource.Id.myZoomageView);
    image.ScaleChange += (_, e) => Title = $"Zoom {e.ScaleFactor:0.00}×";
    image.DoubleTap += (_, e) => Android.Util.Log.Debug("Zoomage", $"Zoom enabled = {e.ZoomEnabled}");

ScaleFactor is relative to the image at rest. DoubleTap fires even with
double-tap zoom disabled. With restricted bounds, outward drags at an edge
can pass to the parent scroll view.

|Latest Release|Downloads|
|:------------:|:------------:|
|[![NuGet Badge ZoomImage-Xamarin](https://img.shields.io/nuget/v/ZoomImage-Xamarin)](https://www.nuget.org/packages/ZoomImage-Xamarin/)|[![NuGet Badge ZoomImage-Xamarin](https://img.shields.io/nuget/dt/ZoomImage-Xamarin)](https://www.nuget.org/packages/ZoomImage-Xamarin/)|

# Using It

Simply add a ```ZoomageView``` as you would any typical ```ImageView``` in Android. The ```scaleType``` that you set on your ```ZoomageView``` will determine the starting size and position of your ```ZoomageView```'s image. This is the inherited ```ImageView.ScaleType``` from Android. With a ```ZoomageView```, the ```fitCenter``` or ```centerInside``` scale types usually make the most sense to use, ```fitCenter``` being Android's default scale type.

```xml
    <RelativeLayout
        xmlns:android="http://schemas.android.com/apk/res/android"
        xmlns:app="http://schemas.android.com/apk/res-auto"
        android:layout_width="match_parent"
        android:layout_height="match_parent">
    
        <com.jsibbold.zoomage.ZoomageView
            android:id="@+id/myZoomageView"
            android:layout_width="match_parent"
            android:layout_height="match_parent"
            android:src="@drawable/my_zoomable_image"
            app:zoomage_restrictBounds="false"
            app:zoomage_animateOnReset="true"
            app:zoomage_autoResetMode="UNDER"
            app:zoomage_autoCenter="true"
            app:zoomage_zoomable="true"
            app:zoomage_translatable="true"
            app:zoomage_minScale="0.6"
            app:zoomage_maxScale="8"
            />
    </RelativeLayout>
```

If using a ```ZoomageView``` with a view pager, it is recommended that [ViewPager2](https://developer.android.com/jetpack/androidx/releases/viewpager2) is used.

## XML Attributes

```
zoomage_restrictBounds="true|false"
```
Restricts the bounds of the image so it does not wander outside the border of the ImageView when it's smaller than the frame size,
and restricts the bounds to stop at the edges of the ImageView when the image is larger than the frame size. Default value is false.

```
zoomage_animateOnReset="true|false"
```
Image will animate back to its starting size whenever it is reset if true, and will snap back to its starting size when false.
Default value is true.

```
zoomage_autoResetMode="UNDER|OVER|ALWAYS|NEVER"
```
Determines at what times the image will reset to its starting size. Note that UNDER, OVER, and ALWAYS all have the effect of
resetting the image to its starting position if its size has not changed. Default value is UNDER.

```
zoomage_autoCenter="true|false"
```
This will cause the image to pull itself into view on-screen if it is partially off-screen. Default value is true.

```
zoomage_minScale="{float greater than 0}"
```
The minimum allowed scale for the image. Ideally this should be less than 1, must be greater than 0, and must
be less than maxScale. Default value is 0.6.

```
zoomage_maxScale="{float greater than 0}"
```
The maximum allowed scale for the image. Ideally this should be greater than 1, must be greater than 0, and must
be greater than minScale. Default value is 8.

```
zoomage_zoomable="true|false"
```
Sets whether zooming is allowed. Default value is true.

```
zoomage_translatable="true|false"
```
Sets whether translation is allowed. Default value is true.

```
zoomage_doubleTapToZoom="true|false"
```
Sets whether double tap to zoom functionality is enabled. Default is true.

```
zoomage_doubleTapToZoomScaleFactor="{float within bounds of min and max scale}"
```
Sets the scale factor for double tap to zoom functionality. Default is 3.

---
**Special thanks to <a href="https://github.com/mchowning">@mchowning</a> for all his help**

# License
```
Copyright 2016 Jeffrey Sibbold

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
```

### Follow me at:

|  LinkedIn  |YouTube|Amazon|Goodreads|Instagram|Cyber Prophets|Sharing Your Stories|
|:----------|:------------:|:------------:|:------------:|:------------:|:------------:|:------------:|
|[![LinkedIn](https://i.sstatic.net/idQWu.png)](https://bit.ly/lfanmixco)|[![YouTube](https://i.sstatic.net/CFPMR.png)](https://youtube.com/c/FedericoNavarrete)|[![Amazon](https://i.sstatic.net/NFOeE.png)](https://www.amazon.com/Federico-Navarrete/e/B08NJTXQRV)|[![Goodreads](https://i.sstatic.net/oBk0g.jpg)](https://www.goodreads.com/author/show/21125413.Federico_Navarrete)|[![Instagram](https://i.sstatic.net/PIfqY.png)](https://www.instagram.com/federico_the_consultant)|[![RedCircle Podcast](https://i.sstatic.net/4XICF.png)](https://redcircle.com/shows/cyber-prophets)|[![RedCircle Podcast](https://i.sstatic.net/4XICF.png)](https://redcircle.com/shows/sharing-your-stories)|
