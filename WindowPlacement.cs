using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Media;
using Forms = System.Windows.Forms;

namespace Zegar;

internal static class WindowPlacement
{
    [StructLayout(LayoutKind.Sequential)] private struct NativeRect { public int Left, Top, Right, Bottom; }
    [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr hwnd, out NativeRect rect);
    [DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr hwnd, IntPtr after, int x, int y, int cx, int cy, uint flags);
    private static IntPtr Handle(Window window) => new WindowInteropHelper(window).Handle;
    public static Point? Position(Window window) => GetWindowRect(Handle(window), out var rect) ? new Point(rect.Left, rect.Top) : null;
    public static void Restore(Window window, double? left, double? top)
    {
        if (left.HasValue && top.HasValue) SetWindowPos(Handle(window), IntPtr.Zero, (int)left.Value, (int)top.Value, 0, 0, 0x0015);
    }
    internal static Rect SnapBounds(Rect bounds, Rect area, double gap, double threshold)
    {
        double left=area.Left+gap, right=area.Right-gap-bounds.Width;
        double top=area.Top+gap, bottom=area.Bottom-gap-bounds.Height;
        double x=bounds.Left, y=bounds.Top;
        if(Math.Abs(x-left)<=threshold) x=left;
        else if(Math.Abs(x-right)<=threshold) x=right;
        if(Math.Abs(y-top)<=threshold) y=top;
        else if(Math.Abs(y-bottom)<=threshold) y=bottom;
        return new Rect(x,y,bounds.Width,bounds.Height);
    }
    private static Rect WorkArea(Rect bounds)
    {
        var area=Forms.Screen.FromRectangle(new System.Drawing.Rectangle((int)bounds.X,(int)bounds.Y,(int)bounds.Width,(int)bounds.Height)).WorkingArea;
        return new Rect(area.X,area.Y,area.Width,area.Height);
    }
    public static void EnableSnapping(Window window, Func<bool> enabled)
    {
        HwndSource.FromHwnd(Handle(window))?.AddHook((IntPtr hwnd,int message,IntPtr wparam,IntPtr lparam,ref bool handled)=>
        {
            if(message==0x0216 && enabled()) // WM_MOVING: adjust the proposed physical rectangle during a drag.
            {
                var native=Marshal.PtrToStructure<NativeRect>(lparam);
                var bounds=new Rect(native.Left,native.Top,native.Right-native.Left,native.Bottom-native.Top);
                double dpi=VisualTreeHelper.GetDpi(window).DpiScaleX;
                var snapped=SnapBounds(bounds,WorkArea(bounds),12*dpi,22*dpi);
                native.Left=(int)snapped.Left;native.Top=(int)snapped.Top;
                native.Right=native.Left+(int)snapped.Width;native.Bottom=native.Top+(int)snapped.Height;
                Marshal.StructureToPtr(native,lparam,false);handled=true;
                return new IntPtr(1);
            }
            return IntPtr.Zero;
        });
    }
    public static void Snap(Window window) => Place(window,null);
    public static void MoveToCorner(Window window,int corner) => Place(window,corner);
    private static void Place(Window window,int? corner)
    {
        if(!GetWindowRect(Handle(window),out var native))return;
        var bounds=new Rect(native.Left,native.Top,native.Right-native.Left,native.Bottom-native.Top);
        var area=WorkArea(bounds);double dpi=VisualTreeHelper.GetDpi(window).DpiScaleX,gap=12*dpi;
        var target=corner.HasValue
            ? new Rect(corner.Value%2==0?area.Left+gap:area.Right-gap-bounds.Width,corner.Value<2?area.Top+gap:area.Bottom-gap-bounds.Height,bounds.Width,bounds.Height)
            : SnapBounds(bounds,area,gap,22*dpi);
        target=Clamp(target,new[]{area});
        SetWindowPos(Handle(window),IntPtr.Zero,(int)target.Left,(int)target.Top,0,0,0x0015);
    }
    public static Rect Clamp(Rect bounds, Rect[] workAreas)
    {
        if (workAreas.Length == 0) return bounds;
        if (workAreas.Any(area => area.Contains(bounds))) return bounds;
        double Intersection(Rect area) { var overlap = Rect.Intersect(bounds, area); return overlap.IsEmpty ? 0 : overlap.Width * overlap.Height; }
        double Distance(Rect area)
        {
            double x = Math.Clamp(bounds.Left, area.Left, area.Right), y = Math.Clamp(bounds.Top, area.Top, area.Bottom);
            return Math.Pow(x-bounds.Left,2)+Math.Pow(y-bounds.Top,2);
        }
        var target = workAreas.OrderByDescending(Intersection).ThenBy(Distance).First();
        double width = Math.Min(bounds.Width, target.Width), height = Math.Min(bounds.Height, target.Height);
        return new Rect(Math.Clamp(bounds.Left,target.Left,target.Right-width), Math.Clamp(bounds.Top,target.Top,target.Bottom-height),width,height);
    }
    public static bool EnsureVisible(Window window)
    {
        IntPtr hwnd = Handle(window);
        if (hwnd == IntPtr.Zero || !GetWindowRect(hwnd,out var native)) return false;
        var bounds = new Rect(native.Left,native.Top,native.Right-native.Left,native.Bottom-native.Top);
        var areas = Forms.Screen.AllScreens.Select(s => new Rect(s.WorkingArea.X,s.WorkingArea.Y,s.WorkingArea.Width,s.WorkingArea.Height)).ToArray();
        var clamped = Clamp(bounds,areas);
        if (clamped == bounds) return false;
        double factor = Math.Min(clamped.Width / Math.Max(1,bounds.Width),clamped.Height / Math.Max(1,bounds.Height));
        var root=window.Content is ClockView view?view.Root:window.Content as FrameworkElement;
        if (factor < 1 && root?.LayoutTransform is ScaleTransform scale)
        {
            root.LayoutTransform = new ScaleTransform(scale.ScaleX*factor,scale.ScaleY*factor);
            window.Width *= factor; window.Height *= factor;
        }
        // All rectangles are physical pixels. Never apply one monitor's DPI transform to another.
        SetWindowPos(hwnd,IntPtr.Zero,(int)clamped.Left,(int)clamped.Top,0,0,0x0015);
        return true;
    }
    public static bool IsButton(DependencyObject? element)
    {
        while (element != null)
        {
            if (element is ButtonBase) return true;
            element = element is Visual ? VisualTreeHelper.GetParent(element) : LogicalTreeHelper.GetParent(element);
        }
        return false;
    }
}
