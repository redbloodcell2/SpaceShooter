using Godot;

public partial class MenuButton : TextureButton
{
    public override void _Ready()
    {
        MouseEntered += OnHover;
        MouseExited += OnExit;
        ButtonDown += OnPress;
        ButtonUp += OnRelease;

    }

    protected virtual void OnHover()
    {
        Modulate = new Color(1.15f, 1.15f, 1.15f);
    }

    protected virtual void OnExit()
    {
        Modulate = Colors.White;
    }

    protected virtual void OnPress()
    {
        Modulate = new Color(0.6f, 0.6f, 0.6f);
    }

    protected virtual void OnRelease()
    {
        Modulate = new Color(1.15f, 1.15f, 1.15f);
    }
    protected virtual void OnDisabled()
    {
        
    }
}