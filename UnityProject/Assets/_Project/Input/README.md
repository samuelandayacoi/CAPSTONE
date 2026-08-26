# Input - First-Person
Current FirstPersonController uses new InputSystem polling via Keyboard.current / Mouse.current.
No .inputactions asset needed for MVP. 
For production:
- Create InputActions asset via Assets > Create > Input Actions
- Add Action Map "Player": Move (WASD), Look (Mouse Delta), Sprint (LeftShift), Jump (Space), Interact (E), Watch (Tab), Pause (Esc)
- Generate C# class and replace polling in FirstPersonController.cs with InputAction callbacks.
