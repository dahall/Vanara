using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace Vanara.PInvoke;

public static partial class Kernel32
{
	/// <summary>Use the console of the parent of the current process.</summary>
	public const uint ATTACH_PARENT_PROCESS = unchecked((uint)-1);

	/// <summary>
	/// An application-defined function used with the SetConsoleCtrlHandler function. A console process uses this function to handle
	/// control signals received by the process. When the signal is received, the system creates a new thread in the process to execute
	/// the function.
	/// </summary>
	/// <param name="CtrlType">The type of control signal received by the handler.</param>
	/// <returns>
	/// If the function handles the control signal, it should return TRUE (1). If it returns FALSE (0), the next handler function in the
	/// list of handlers for this process is used.
	/// </returns>
	[return: MarshalAs(UnmanagedType.Bool)]
	public delegate bool HandlerRoutine(CTRL_EVENT CtrlType);

	/// <summary>The mode of console allocation.</summary>
	[PInvokeData("ConsoleApi.h")]
	public enum ALLOC_CONSOLE_MODE
	{
		/// <summary>Allocate a console session if one was requested by the parent process.</summary>
		ALLOC_CONSOLE_MODE_DEFAULT = 0,

		/// <summary>Allocate a console session with a window, even if this process was created with <b>CREATE_NO_CONSOLE</b> or <b>DETACHED_PROCESS</b>.</summary>
		ALLOC_CONSOLE_MODE_NEW_WINDOW = 1,

		/// <summary>Allocate a console session without a window, even if this process was created with <b>CREATE_NEW_WINDOW</b> or <b>DETACHED_PROCESS</b>.</summary>
		ALLOC_CONSOLE_MODE_NO_WINDOW = 2
	}

	/// <summary>The result of <b>AllocConsoleWithOptions</b>.</summary>
	[PInvokeData("ConsoleApi.h")]
	public enum ALLOC_CONSOLE_RESULT
	{
		/// <summary>
		/// No console was created, because <b>ALLOC_CONSOLE_MODE_DEFAULT</b> was used and the parent process asked for none to be created.
		/// </summary>
		ALLOC_CONSOLE_RESULT_NO_CONSOLE = 0,

		/// <summary>A new console session was created as a result of this call. The resulting behavior is identical to <c><b>AllocConsole</b></c>.</summary>
		ALLOC_CONSOLE_RESULT_NEW_CONSOLE = 1,

		/// <summary>
		/// The process has attached itself to an existing console session, inherited by the parent process. The resulting
		/// behavior is identical to <c><b>AttachConsole</b></c>.
		/// </summary>
		ALLOC_CONSOLE_RESULT_EXISTING_CONSOLE = 2
	}

	/// <summary>
	/// Character attributes can be divided into two classes: color and DBCS. The following attributes are defined in the Wincon.h
	/// header file.
	/// </summary>
	[PInvokeData("wincon.h")]
	[Flags]
	public enum CHARACTER_ATTRIBUTE : ushort
	{
		/// <summary>Text color contains blue.</summary>
		FOREGROUND_BLUE = 1,

		/// <summary>Text color contains green.</summary>
		FOREGROUND_GREEN = 2,

		/// <summary>Text color contains red.</summary>
		FOREGROUND_RED = 4,

		/// <summary>Text color is intensified.</summary>
		FOREGROUND_INTENSITY = 8,

		/// <summary>Background color contains blue.</summary>
		BACKGROUND_BLUE = 16,

		/// <summary>Background color contains green.</summary>
		BACKGROUND_GREEN = 32,

		/// <summary>Background color contains red.</summary>
		BACKGROUND_RED = 64,

		/// <summary>Background color is intensified.</summary>
		BACKGROUND_INTENSITY = 128,

		/// <summary>Leading byte.</summary>
		COMMON_LVB_LEADING_BYTE = 256,

		/// <summary>Trailing byte.</summary>
		COMMON_LVB_TRAILING_BYTE = 512,

		/// <summary>Top horizontal.</summary>
		COMMON_LVB_GRID_HORIZONTAL = 1024,

		/// <summary>Left vertical.</summary>
		COMMON_LVB_GRID_LVERTICAL = 2048,

		/// <summary>Right vertical.</summary>
		COMMON_LVB_GRID_RVERTICAL = 4096,

		/// <summary>Reverse foreground and background attributes.</summary>
		COMMON_LVB_REVERSE_VIDEO = 16384,

		/// <summary>Underscore.</summary>
		COMMON_LVB_UNDERSCORE = 32768,
	}

	/// <summary>Used by <see cref="GetConsoleMode(HFILE, out CONSOLE_INPUT_MODE)"/> and <see cref="SetConsoleMode(HFILE, CONSOLE_INPUT_MODE)"/>.</summary>
	[PInvokeData("ConsoleApi.h", MSDNShortId = "49adf618-196d-4490-93ca-cd177807f58e")]
	[Flags]
	public enum CONSOLE_INPUT_MODE : uint
	{
		/// <summary></summary>
		NONE = 0U,

		/// <summary>
		/// CTRL+C is processed by the system and is not placed in the input buffer. If the input buffer is being read by ReadFile or
		/// ReadConsole, other control keys are processed by the system and are not returned in the ReadFile or ReadConsole buffer. If
		/// the ENABLE_LINE_INPUT mode is also enabled, backspace, carriage return, and line feed characters are handled by the system.
		/// </summary>
		ENABLE_PROCESSED_INPUT = 0x0001,

		/// <summary>
		/// The ReadFile or ReadConsole function returns only when a carriage return character is read. If this mode is disabled, the
		/// functions return when one or more characters are available.
		/// </summary>
		ENABLE_LINE_INPUT = 0x0002,

		/// <summary>
		/// Characters read by the ReadFile or ReadConsole function are written to the active screen buffer as they are read. This mode
		/// can be used only if the ENABLE_LINE_INPUT mode is also enabled.
		/// </summary>
		ENABLE_ECHO_INPUT = 0x0004,

		/// <summary>
		/// User interactions that change the size of the console screen buffer are reported in the console's input buffer. Information
		/// about these events can be read from the input buffer by applications using the ReadConsoleInput function, but not by those
		/// using ReadFile or ReadConsole.
		/// </summary>
		ENABLE_WINDOW_INPUT = 0x0008,

		/// <summary>
		/// If the mouse pointer is within the borders of the console window and the window has the keyboard focus, mouse events
		/// generated by mouse movement and button presses are placed in the input buffer. These events are discarded by ReadFile or
		/// ReadConsole, even when this mode is enabled.
		/// </summary>
		ENABLE_MOUSE_INPUT = 0x0010,

		/// <summary>
		/// When enabled, text entered in a console window will be inserted at the current cursor location and all text following that
		/// location will not be overwritten. When disabled, all following text will be overwritten.
		/// </summary>
		ENABLE_INSERT_MODE = 0x0020,

		/// <summary>
		/// This flag enables the user to use the mouse to select and edit text. To enable this mode, use <c>ENABLE_QUICK_EDIT_MODE |
		/// ENABLE_EXTENDED_FLAGS</c>. To disable this mode, use ENABLE_EXTENDED_FLAGS without this flag.
		/// </summary>
		ENABLE_QUICK_EDIT_MODE = 0x0040,

		/// <summary>Use with ENABLE_QUICK_EDIT_MODE to enable or disable that flag.</summary>
		ENABLE_EXTENDED_FLAGS = 0x0080,

		/// <summary>Undocumented. Causes error in SetConsoleMode if used.</summary>
		ENABLE_AUTO_POSITION = 0x0100,

		/// <summary>
		/// Setting this flag directs the Virtual Terminal processing engine to convert user input received by the console window into
		/// Console Virtual Terminal Sequences that can be retrieved by a supporting application through WriteFile or WriteConsole
		/// functions. The typical usage of this flag is intended in conjunction with ENABLE_VIRTUAL_TERMINAL_PROCESSING on the output
		/// handle to connect to an application that communicates exclusively via virtual terminal sequences.
		/// </summary>
		ENABLE_VIRTUAL_TERMINAL_INPUT = 0x0200,
	}

	/// <summary>Used by <see cref="GetConsoleMode(HFILE, out CONSOLE_OUTPUT_MODE)"/> and <see cref="SetConsoleMode(HFILE, CONSOLE_OUTPUT_MODE)"/>.</summary>
	[PInvokeData("ConsoleApi.h", MSDNShortId = "49adf618-196d-4490-93ca-cd177807f58e")]
	[Flags]
	public enum CONSOLE_OUTPUT_MODE : uint
	{
		/// <summary>
		/// Characters written by the WriteFile or WriteConsole function or echoed by the ReadFile or ReadConsole function are examined
		/// for ASCII control sequences and the correct action is performed. Backspace, tab, bell, carriage return, and line feed
		/// characters are processed.
		/// </summary>
		ENABLE_PROCESSED_OUTPUT = 0x0001,

		/// <summary>
		/// When writing with WriteFile or WriteConsole or echoing with ReadFile or ReadConsole, the cursor moves to the beginning of
		/// the next row when it reaches the end of the current row. This causes the rows displayed in the console window to scroll up
		/// automatically when the cursor advances beyond the last row in the window. It also causes the contents of the console screen
		/// buffer to scroll up (discarding the top row of the console screen buffer) when the cursor advances beyond the last row in
		/// the console screen buffer. If this mode is disabled, the last character in the row is overwritten with any subsequent characters.
		/// </summary>
		ENABLE_WRAP_AT_EOL_OUTPUT = 0x0002,

		/// <summary>
		/// When writing with WriteFile or WriteConsole, characters are parsed for VT100 and similar control character sequences that
		/// control cursor movement, color/font mode, and other operations that can also be performed via the existing Console APIs. For
		/// more information, see Console Virtual Terminal Sequences.
		/// </summary>
		ENABLE_VIRTUAL_TERMINAL_PROCESSING = 0x0004,

		/// <summary>
		/// When writing with WriteFile or WriteConsole, this adds an additional state to end-of-line wrapping that can delay the cursor
		/// move and buffer scroll operations.
		/// <para>
		/// Normally when ENABLE_WRAP_AT_EOL_OUTPUT is set and text reaches the end of the line, the cursor will immediately move to the
		/// next line and the contents of the buffer will scroll up by one line. In contrast with this flag set, the scroll operation
		/// and cursor move is delayed until the next character arrives. The written character will be printed in the final position on
		/// the line and the cursor will remain above this character as if ENABLE_WRAP_AT_EOL_OUTPUT was off, but the next printable
		/// character will be printed as if ENABLE_WRAP_AT_EOL_OUTPUT is on. No overwrite will occur. Specifically, the cursor quickly
		/// advances down to the following line, a scroll is performed if necessary, the character is printed, and the cursor advances
		/// one more position.
		/// </para>
		/// <para>
		/// The typical usage of this flag is intended in conjunction with setting ENABLE_VIRTUAL_TERMINAL_PROCESSING to better emulate
		/// a terminal emulator where writing the final character on the screen (in the bottom right corner) without triggering an
		/// immediate scroll is the desired behavior.
		/// </para>
		/// </summary>
		DISABLE_NEWLINE_AUTO_RETURN = 0x0008,

		/// <summary>
		/// The APIs for writing character attributes including WriteConsoleOutput and WriteConsoleOutputAttribute allow the usage of
		/// flags from character attributes to adjust the color of the foreground and background of text. Additionally, a range of DBCS
		/// flags was specified with the COMMON_LVB prefix. Historically, these flags only functioned in DBCS code pages for Chinese,
		/// Japanese, and Korean languages. With exception of the leading byte and trailing byte flags, the remaining flags describing
		/// line drawing and reverse video (swap foreground and background colors) can be useful for other languages to emphasize
		/// portions of output.
		/// <para>
		/// With exception of the leading byte and trailing byte flags, the remaining flags describing line drawing and reverse video
		/// (swap foreground and background colors) can be useful for other languages to emphasize portions of output.
		/// </para>
		/// <para>Setting this console mode flag will allow these attributes to be used in every code page on every language.</para>
		/// <para>
		/// It is off by default to maintain compatibility with known applications that have historically taken advantage of the console
		/// ignoring these flags on non-CJK machines to store bits in these fields for their own purposes or by accident.
		/// </para>
		/// <para>
		/// Note that using the ENABLE_VIRTUAL_TERMINAL_PROCESSING mode can result in LVB grid and reverse video flags being set while
		/// this flag is still off if the attached application requests underlining or inverse video via Console Virtual Terminal Sequences.
		/// </para>
		/// </summary>
		ENABLE_LVB_GRID_WORLDWIDE = 0x0010,
	}

	/// <summary>The console selection indicator for <see cref="CONSOLE_SELECTION_INFO.dwFlags"/>.</summary>
	[PInvokeData("ConsoleApi3.h")]
	[Flags]
	public enum CONSOLE_SELECTION
	{
		/// <summary>Mouse is down</summary>
		CONSOLE_MOUSE_DOWN = 0x0008,

		/// <summary>Selecting with the mouse</summary>
		CONSOLE_MOUSE_SELECTION = 0x0004,

		/// <summary>No selection</summary>
		CONSOLE_NO_SELECTION = 0x0000,

		/// <summary>Selection has begun</summary>
		CONSOLE_SELECTION_IN_PROGRESS = 0x0001,

		/// <summary>Selection rectangle is not empty</summary>
		CONSOLE_SELECTION_NOT_EMPTY = 0x0002,
	}

	/// <summary>The type of console screen buffer to create.</summary>
	[PInvokeData("Wincon.h")]
	public enum CONSOLE_TEXTMODE
	{
		/// <summary>The console textmode buffer.</summary>
		CONSOLE_TEXTMODE_BUFFER = 1
	}

	/// <summary>The state of the control keys.</summary>
	[PInvokeData("Wincon.h")]
	[Flags]
	public enum CONTROL_KEY_STATE
	{
		/// <summary></summary>
		NONE = 0,

		/// <summary>The CAPS LOCK light is on.</summary>
		CAPSLOCK_ON = 0x0080,

		/// <summary>The key is enhanced.</summary>
		ENHANCED_KEY = 0x0100,

		/// <summary>The left ALT key is pressed.</summary>
		LEFT_ALT_PRESSED = 0x0002,

		/// <summary>The left CTRL key is pressed.</summary>
		LEFT_CTRL_PRESSED = 0x0008,

		/// <summary>The NUM LOCK light is on.</summary>
		NUMLOCK_ON = 0x0020,

		/// <summary>The right ALT key is pressed.</summary>
		RIGHT_ALT_PRESSED = 0x0001,

		/// <summary>The right CTRL key is pressed.</summary>
		RIGHT_CTRL_PRESSED = 0x0004,

		/// <summary>The SCROLL LOCK light is on.</summary>
		SCROLLLOCK_ON = 0x0040,

		/// <summary>The SHIFT key is pressed.</summary>
		SHIFT_PRESSED = 0x0010,
	}

	/// <summary>The type of signal to be generated.</summary>
	[PInvokeData("Wincon.h")]
	public enum CTRL_EVENT
	{
		/// <summary>
		/// Generates a CTRL+C signal. This signal cannot be generated for process groups. If dwProcessGroupId is nonzero, this function
		/// will succeed, but the CTRL+C signal will not be received by processes within the specified process group.
		/// </summary>
		CTRL_C_EVENT = 0,

		/// <summary>Generates a CTRL+BREAK signal.</summary>
		CTRL_BREAK_EVENT = 1,

		/// <summary>
		/// A signal that the system sends to all processes attached to a console when the user closes the console (either by clicking
		/// Close on the console window's window menu, or by clicking the End Task button command from Task Manager).
		/// </summary>
		CTRL_CLOSE_EVENT = 2,

		/// <summary>
		/// A signal that the system sends to all console processes when a user is logging off. This signal does not indicate which user
		/// is logging off, so no assumptions can be made.
		/// <para>
		/// Note that this signal is received only by services. Interactive applications are terminated at logoff, so they are not
		/// present when the system sends this signal.
		/// </para>
		/// </summary>
		CTRL_LOGOFF_EVENT = 5,

		/// <summary>
		/// A signal that the system sends when the system is shutting down. Interactive applications are not present by the time the
		/// system sends this signal, therefore it can be received only be services in this situation. Services also have their own
		/// notification mechanism for shutdown events. For more information, see Handler.
		/// <para>This signal can also be generated by an application using GenerateConsoleCtrlEvent.</para>
		/// </summary>
		CTRL_SHUTDOWN_EVENT = 6,
	}

	/// <summary>The type of input event.</summary>
	[PInvokeData("Wincon.h")]
	[Flags]
	public enum EVENT_TYPE : ushort
	{
		/// <summary>The Event member contains a KEY_EVENT_RECORD structure with information about a keyboard event.</summary>
		KEY_EVENT = 0x0001,

		/// <summary>
		/// The Event member contains a MOUSE_EVENT_RECORD structure with information about a mouse movement or button press event.
		/// </summary>
		MOUSE_EVENT = 0x0002,

		/// <summary>
		/// The Event member contains a WINDOW_BUFFER_SIZE_RECORD structure with information about the new size of the console screen buffer.
		/// </summary>
		WINDOW_BUFFER_SIZE_EVENT = 0x0004,

		/// <summary>The Event member contains a MENU_EVENT_RECORD structure. These events are used internally and should be ignored.</summary>
		MENU_EVENT = 0x0008,

		/// <summary>The Event member contains a FOCUS_EVENT_RECORD structure.</summary>
		FOCUS_EVENT = 0x0010
	}

	/// <summary>The display mode of the console.</summary>
	[PInvokeData("Wincon.h")]
	public enum GET_CONSOLE_DISPLAY_MODE
	{
		/// <summary>
		/// Full-screen console. The console is in this mode as soon as the window is maximized. At this point, the transition to
		/// full-screen mode can still fail.
		/// </summary>
		CONSOLE_FULLSCREEN = 1,

		/// <summary>
		/// Full-screen console communicating directly with the video hardware. This mode is set after the console is in
		/// CONSOLE_FULLSCREEN mode to indicate that the transition to full-screen mode has completed.
		/// </summary>
		CONSOLE_FULLSCREEN_HARDWARE = 2
	}

	/// <summary>The status of the mouse buttons.</summary>
	[PInvokeData("Wincon.h")]
	[Flags]
	public enum MOUSE_BUTTON_STATE
	{
		/// <summary></summary>
		NONE = 0,

		/// <summary>The leftmost mouse button.</summary>
		FROM_LEFT_1ST_BUTTON_PRESSED = 1,

		/// <summary>The second button from the left.</summary>
		RIGHTMOST_BUTTON_PRESSED = 2,

		/// <summary>The third button from the left.</summary>
		FROM_LEFT_2ND_BUTTON_PRESSED = 4,

		/// <summary>The fourth button from the left.</summary>
		FROM_LEFT_3RD_BUTTON_PRESSED = 8,

		/// <summary>The rightmost mouse button.</summary>
		FROM_LEFT_4TH_BUTTON_PRESSED = 16,
	}

	/// <summary>The type of mouse event.</summary>
	[PInvokeData("Wincon.h")]
	[Flags]
	public enum MOUSE_EVENT_FLAG
	{
		/// <summary></summary>
		NONE = 0,

		/// <summary>
		/// The second click (button press) of a double-click occurred. The first click is returned as a regular button-press event.
		/// </summary>
		DOUBLE_CLICK = 0x0002,

		/// <summary>
		/// The horizontal mouse wheel was moved. If the high word of the dwButtonState member contains a positive value, the wheel was
		/// rotated to the right. Otherwise, the wheel was rotated to the left.
		/// </summary>
		MOUSE_HWHEELED = 0x0008,

		/// <summary>A change in mouse position occurred.</summary>
		MOUSE_MOVED = 0x0001,

		/// <summary>
		/// The vertical mouse wheel was moved. If the high word of the dwButtonState member contains a positive value, the wheel was
		/// rotated forward, away from the user. Otherwise, the wheel was rotated backward, toward the user.
		/// </summary>
		MOUSE_WHEELED = 0x0004,
	}

	/// <summary>Flags for <see cref="CreatePseudoConsole"/>.</summary>
	[PInvokeData("ConsoleApi.h")]
	public enum PSEUDOCONSOLE
	{
		/// <summary>Perform a standard pseudoconsole creation.</summary>
		PSEUDOCONSOLE_STANDARD = 0,

		/// <summary>The created pseudoconsole session will attempt to inherit the cursor position of the parent console.</summary>
		PSEUDOCONSOLE_INHERIT_CURSOR = 1,
	}

	/// <summary>The display mode of the console.</summary>
	[PInvokeData("Wincon.h")]
	public enum SET_CONSOLE_DISPLAY_MODE
	{
		/// <summary>Text is displayed in full-screen mode.</summary>
		CONSOLE_FULLSCREEN_MODE = 1,

		/// <summary>Text is displayed in a console window.</summary>
		CONSOLE_WINDOWED_MODE = 2,
	}

	/// <summary>Defines a console alias for the specified executable.</summary>
	/// <param name="Source">The console alias to be mapped to the text specified by Target.</param>
	/// <param name="Target">The text to be substituted for Source. If this parameter is <c>NULL</c>, then the console alias is removed.</param>
	/// <param name="ExeName">The name of the executable file for which the console alias is to be defined.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is <c>TRUE</c>.</para>
	/// <para>If the function fails, the return value is <c>FALSE</c>. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI AddConsoleAlias( _In_ LPCTSTR Source, _In_ LPCTSTR Target, _In_ LPCTSTR ExeName );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool AddConsoleAlias(string Source, [Optional] string? Target, string ExeName);

	/// <summary>Allocates a new console for the calling process.</summary>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI AllocConsole(void);
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool AllocConsole();

	/// <summary>
	/// Optionally allocates a new console for the calling process, while allowing you to specify the visibility of the new
	/// console window.
	/// </summary>
	/// <param name="allocOptions">
	/// [in, optional] A <c><b>ALLOC_CONSOLE_OPTIONS</b></c> structure that controls how this function allocates a window.
	/// </param>
	/// <param name="result">
	/// <para>[out, optional] Receives one of the following values:</para>
	/// <list type="table">
	/// <listheader>
	/// <description>Value</description>
	/// <description>Meaning</description>
	/// </listheader>
	/// <item>
	/// <description><b>ALLOC_CONSOLE_RESULT_NO_CONSOLE</b> 0</description>
	/// <description>
	/// No console was created, because <b>ALLOC_CONSOLE_MODE_DEFAULT</b> was used and the parent process asked for none to be created.
	/// </description>
	/// </item>
	/// <item>
	/// <description><b>ALLOC_CONSOLE_RESULT_NEW_CONSOLE</b> 1</description>
	/// <description>
	/// A new console session was created as a result of this call. The resulting behavior is identical to <c><b>AllocConsole</b></c>.
	/// </description>
	/// </item>
	/// <item>
	/// <description><b>ALLOC_CONSOLE_RESULT_EXISTING_CONSOLE</b> 2</description>
	/// <description>
	/// The process has attached itself to an existing console session, inherited by the parent process. The resulting behavior is
	/// identical to <c><b>AttachConsole</b></c>.
	/// </description>
	/// </item>
	/// </list>
	/// </param>
	/// <returns>
	/// <para>Type: <b>HRESULT</b></para>
	/// <para>If this method succeeds, it returns <b>S_OK</b>. Otherwise, it returns an <b>HRESULT</b> error code.</para>
	/// </returns>
	/// <remarks>
	/// <para>
	/// Unlike with <c><b>AllocConsole</b></c> or <c><b>AttachConsole</b></c>, calling this method when already connected to a
	/// console session does not result in an error. The result parameter will be set to
	/// <b>ALLOC_CONSOLE_RESULT_EXISTING_CONSOLE</b> in that case.
	/// </para>
	/// <para>
	/// A process can use the <c><b>FreeConsole</b></c> function to detach itself from its current console. A console is closed
	/// when the last process attached to it terminates or calls <b>FreeConsole</b>.
	/// </para>
	/// </remarks>
	// https://learn.microsoft.com/en-us/windows/console/allocconsolewithoptions
	// HRESULT WINAPI AllocConsoleWithOptions( _In_opt_ PALLOC_CONSOLE_OPTIONS allocOptions, _Out_opt_ PALLOC_CONSOLE_RESULT result );
	[PInvokeData("ConsoleApi.h")]
	[DllImport(Lib.Kernel32, SetLastError = false, ExactSpelling = true)]
	public static extern HRESULT AllocConsoleWithOptions([In, Optional, StructPointer(typeof(ALLOC_CONSOLE_OPTIONS))] IntPtr allocOptions,
		out ALLOC_CONSOLE_RESULT result);

	/// <summary>Attaches the calling process to the console of the specified process.</summary>
	/// <param name="dwProcessId">
	/// <para>The identifier of the process whose console is to be used. This parameter can be one of the following values.</para>
	/// <para>
	/// <list type="table">
	/// <listheader>
	/// <term>Value</term>
	/// <term>Meaning</term>
	/// </listheader>
	/// <item>
	/// <term>pid</term>
	/// <term>Use the console of the specified process.</term>
	/// </item>
	/// <item>
	/// <term>ATTACH_PARENT_PROCESS (DWORD)-1</term>
	/// <term>Use the console of the parent of the current process.</term>
	/// </item>
	/// </list>
	/// </para>
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI AttachConsole( _In_ DWORD dwProcessId );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool AttachConsole(uint dwProcessId);

	/// <summary>Closes a pseudoconsole from the given handle.</summary>
	/// <param name="hPC">[in] A handle to an active psuedoconsole as opened by CreatePseudoConsole.</param>
	/// <returns>none</returns>
	/// <remarks>
	/// <para>Upon closing a pseudoconsole, client applications attached to the session will be terminated as well.</para>
	/// <para>A final painted frame may arrive on
	/// <code>hOutput</code>
	/// from the pseudoconsole when this API is called. It is expected that the caller will drain this information from the
	/// communication channel buffer and either present it or discard it. Failure to drain the buffer may cause the Close call to wait
	/// indefinitely until it is drained or the communication channels are broken another way.
	/// </para>
	/// </remarks>
	// https://docs.microsoft.com/en-us/windows/console/closepseudoconsole void WINAPI ClosePseudoConsole( _In_ HPCON hPC );
	[DllImport(Lib.Kernel32, SetLastError = false, ExactSpelling = true)]
	[PInvokeData("ConsoleApi.h")]
	public static extern void ClosePseudoConsole([In] HPCON hPC);

	/// <summary>Creates a console screen buffer.</summary>
	/// <param name="dwDesiredAccess">
	/// The access to the console screen buffer. For a list of access rights, see Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="dwShareMode">
	/// <para>This parameter can be zero, indicating that the buffer cannot be shared, or it can be one or more of the following values.</para>
	/// <para>
	/// <list type="table">
	/// <listheader>
	/// <term>Value</term>
	/// <term>Meaning</term>
	/// </listheader>
	/// <item>
	/// <term>FILE_SHARE_READ 0x00000001</term>
	/// <term>Other open operations can be performed on the console screen buffer for read access.</term>
	/// </item>
	/// <item>
	/// <term>FILE_SHARE_WRITE 0x00000002</term>
	/// <term>Other open operations can be performed on the console screen buffer for write access.</term>
	/// </item>
	/// </list>
	/// </para>
	/// </param>
	/// <param name="lpSecurityAttributes">
	/// A pointer to a <c>SECURITY_ATTRIBUTES</c> structure that determines whether the returned handle can be inherited by child
	/// processes. If lpSecurityAttributes is <c>NULL</c>, the handle cannot be inherited. The <c>lpSecurityDescriptor</c> member of the
	/// structure specifies a security descriptor for the new console screen buffer. If lpSecurityAttributes is <c>NULL</c>, the console
	/// screen buffer gets a default security descriptor. The ACLs in the default security descriptor for a console screen buffer come
	/// from the primary or impersonation token of the creator.
	/// </param>
	/// <param name="dwFlags">The type of console screen buffer to create. The only supported screen buffer type is <c>CONSOLE_TEXTMODE_BUFFER</c>.</param>
	/// <param name="lpScreenBufferData">Reserved; should be <c>NULL</c>.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is a handle to the new console screen buffer.</para>
	/// <para>If the function fails, the return value is <c>INVALID_HANDLE_VALUE</c>. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// HANDLE WINAPI CreateConsoleScreenBuffer( _In_ DWORD dwDesiredAccess, _In_ DWORD dwShareMode, _In_opt_ const SECURITY_ATTRIBUTES
	// *lpSecurityAttributes, _In_ DWORD dwFlags, _Reserved_ LPVOID lpScreenBufferData );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	public static extern SafeHFILE CreateConsoleScreenBuffer(ACCESS_MASK dwDesiredAccess, FileShare dwShareMode,
		[Optional] SECURITY_ATTRIBUTES? lpSecurityAttributes, CONSOLE_TEXTMODE dwFlags = CONSOLE_TEXTMODE.CONSOLE_TEXTMODE_BUFFER, IntPtr lpScreenBufferData = default);

	/// <summary>Creates a new pseudoconsole object for the calling process.</summary>
	/// <param name="size">
	/// [in] The dimensions of the window/buffer in count of characters that will be used on initial creation of the pseudoconsole. This
	/// can be adjusted later with ResizePseudoConsole.
	/// </param>
	/// <param name="hInput">
	/// [in] An open handle to a stream of data that represents user input to the device. This is currently restricted to synchronous I/O.
	/// </param>
	/// <param name="hOutput">
	/// [in] An open handle to a stream of data that represents application output from the device. This is currently restricted to
	/// synchronous I/O.
	/// </param>
	/// <param name="dwFlags">
	/// <para>[in] The value can be one of the following:</para>
	/// <list type="table">
	/// <listheader>
	/// <term>Value</term>
	/// <term>Meaning</term>
	/// </listheader>
	/// <item>
	/// <term>0</term>
	/// <term>Perform a standard pseudoconsole creation.</term>
	/// </item>
	/// <item>
	/// <term>PSEUDOCONSOLE_INHERIT_CURSOR (DWORD)1</term>
	/// <term>The created pseudoconsole session will attempt to inherit the cursor position of the parent console.</term>
	/// </item>
	/// </list>
	/// </param>
	/// <param name="phPC">[out] Pointer to a location that will receive a handle to the new pseudoconsole device.</param>
	/// <returns>
	/// <para>Type: <c>HRESULT</c></para>
	/// <para>If this method succeeds, it returns <c>S_OK</c>. Otherwise, it returns an <c>HRESULT</c> error code.</para>
	/// </returns>
	/// <remarks>
	/// <para>
	/// This function is primarily used by applications attempting to be a terminal window for a command-line user interface (CUI)
	/// application. The callers become responsible for presentation of the information on the output stream and for collecting user
	/// input and serializing it into the input stream.
	/// </para>
	/// <para>The input and output streams encoded as UTF-8 contain plain text interleaved with Virtual Terminal Sequences.</para>
	/// <para>
	/// On the output stream, the virtual terminal sequences can be decoded by the calling application to layout and present the plain
	/// text in a display window.
	/// </para>
	/// <para>
	/// On the input stream, plain text represents standard keyboard keys input by a user. More complicated operations are represented
	/// by encoding control keys and mouse movements as virtual terminal sequences embedded in this stream.
	/// </para>
	/// <para>The handle created by this function must be closed with ClosePseudoConsole when operations are complete.</para>
	/// <para>If using
	/// <code>PSEUDOCONSOLE_INHERIT_CURSOR</code>
	/// , the calling application should be prepared to respond to the request for the cursor state in an asynchronous fashion on a
	/// background thread by forwarding or interpreting the request for cursor information that will be received on
	/// <code>hOutput</code>
	/// and replying on
	/// <code>hInput</code>
	/// . Failure to do so may cause the calling application to hang while making another request of the pseudoconsole system.
	/// </para>
	/// </remarks>
	// https://docs.microsoft.com/en-us/windows/console/createpseudoconsole HRESULT WINAPI CreatePseudoConsole( _In_ COORD size, _In_
	// HANDLE hInput, _In_ HANDLE hOutput, _In_ DWORD dwFlags, _Out_ HPCON* phPC );
	[DllImport(Lib.Kernel32, SetLastError = false, ExactSpelling = true)]
	[PInvokeData("ConsoleApi.h")]
	public static extern HRESULT CreatePseudoConsole([In] COORD size, [In] HFILE hInput, [In] HFILE hOutput, [In] PSEUDOCONSOLE dwFlags, [AddAsCtor] out SafeHPCON phPC);

	/// <summary>
	/// Sets the character attributes for a specified number of character cells, beginning at the specified coordinates in a screen buffer.
	/// </summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_WRITE</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="wAttribute">
	/// The attributes to use when writing to the console screen buffer. For more information, see Character Attributes.
	/// </param>
	/// <param name="nLength">The number of character cells to be set to the specified color attributes.</param>
	/// <param name="dwWriteCoord">
	/// A <c>COORD</c> structure that specifies the character coordinates of the first cell whose attributes are to be set.
	/// </param>
	/// <param name="lpNumberOfAttrsWritten">
	/// A pointer to a variable that receives the number of character cells whose attributes were actually set.
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI FillConsoleOutputAttribute( _In_ HANDLE hConsoleOutput, _In_ WORD wAttribute, _In_ DWORD nLength, _In_ COORD
	// dwWriteCoord, _Out_ LPDWORD lpNumberOfAttrsWritten );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool FillConsoleOutputAttribute([In] HFILE hConsoleOutput, CHARACTER_ATTRIBUTE wAttribute, uint nLength, COORD dwWriteCoord, out uint lpNumberOfAttrsWritten);

	/// <summary>Writes a character to the console screen buffer a specified number of times, beginning at the specified coordinates.</summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_WRITE</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="cCharacter">The character to be written to the console screen buffer.</param>
	/// <param name="nLength">The number of character cells to which the character should be written.</param>
	/// <param name="dwWriteCoord">
	/// A <c>COORD</c> structure that specifies the character coordinates of the first cell to which the character is to be written.
	/// </param>
	/// <param name="lpNumberOfCharsWritten">
	/// A pointer to a variable that receives the number of characters actually written to the console screen buffer.
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI FillConsoleOutputCharacter( _In_ HANDLE hConsoleOutput, _In_ TCHAR cCharacter, _In_ DWORD nLength, _In_ COORD
	// dwWriteCoord, _Out_ LPDWORD lpNumberOfCharsWritten );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool FillConsoleOutputCharacter([In] HFILE hConsoleOutput, char cCharacter, uint nLength, COORD dwWriteCoord, out uint lpNumberOfCharsWritten);

	/// <summary>Flushes the console input buffer. All input records currently in the input buffer are discarded.</summary>
	/// <param name="hConsoleInput">
	/// A handle to the console input buffer. The handle must have the <c>GENERIC_WRITE</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI FlushConsoleInputBuffer( _In_ HANDLE hConsoleInput );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool FlushConsoleInputBuffer([In] HFILE hConsoleInput);

	/// <summary>Detaches the calling process from its console.</summary>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI FreeConsole(void);
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool FreeConsole();

	/// <summary>Sends a specified signal to a console process group that shares the console associated with the calling process.</summary>
	/// <param name="dwCtrlEvent">
	/// <para>The type of signal to be generated. This parameter can be one of the following values.</para>
	/// <para>
	/// <list type="table">
	/// <listheader>
	/// <term>Value</term>
	/// <term>Meaning</term>
	/// </listheader>
	/// <item>
	/// <term>CTRL_C_EVENT 0</term>
	/// <term>
	/// Generates a CTRL+C signal. This signal cannot be generated for process groups. If dwProcessGroupId is nonzero, this function
	/// will succeed, but the CTRL+C signal will not be received by processes within the specified process group.
	/// </term>
	/// </item>
	/// <item>
	/// <term>CTRL_BREAK_EVENT 1</term>
	/// <term>Generates a CTRL+BREAK signal.</term>
	/// </item>
	/// </list>
	/// </para>
	/// </param>
	/// <param name="dwProcessGroupId">
	/// <para>
	/// The identifier of the process group to receive the signal. A process group is created when the <c>CREATE_NEW_PROCESS_GROUP</c>
	/// flag is specified in a call to the <c>CreateProcess</c> function. The process identifier of the new process is also the process
	/// group identifier of a new process group. The process group includes all processes that are descendants of the root process. Only
	/// those processes in the group that share the same console as the calling process receive the signal. In other words, if a process
	/// in the group creates a new console, that process does not receive the signal, nor do its descendants.
	/// </para>
	/// <para>If this parameter is zero, the signal is generated in all processes that share the console of the calling process.</para>
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI GenerateConsoleCtrlEvent( _In_ DWORD dwCtrlEvent, _In_ DWORD dwProcessGroupId );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GenerateConsoleCtrlEvent(CTRL_EVENT dwCtrlEvent, uint dwProcessGroupId);

	/// <summary>Gets the background console color from a <see cref="CHARACTER_ATTRIBUTE"/> value.</summary>
	/// <param name="ca">The <c>CHARACTER_ATTRIBUTE</c> value.</param>
	/// <returns>The extracted background console color.</returns>
	public static ConsoleColor GetBackgroundColor(this CHARACTER_ATTRIBUTE ca) => (ConsoleColor)(((ushort)ca & 0x00F0) >> 4);

	/// <summary>Retrieves the text for the specified console alias and executable.</summary>
	/// <param name="lpSource">The console alias whose text is to be retrieved.</param>
	/// <param name="lpTargetBuffer">A pointer to a buffer that receives the text associated with the console alias.</param>
	/// <param name="TargetBufferLength">The size of the buffer pointed to by lpTargetBuffer, in bytes.</param>
	/// <param name="lpExeName">The name of the executable file.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// DWORD WINAPI GetConsoleAlias( _In_ StrPtrAuto lpSource, _Out_ StrPtrAuto lpTargetBuffer, _In_ DWORD TargetBufferLength, _In_ StrPtrAuto
	// lpExeName );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetConsoleAlias(string lpSource, [SizeDef(nameof(TargetBufferLength))] StringBuilder lpTargetBuffer, [Range(0, 8191)] uint TargetBufferLength, string lpExeName);

	/// <summary>Retrieves the text for the specified console alias and executable.</summary>
	/// <param name="lpSource">The console alias whose text is to be retrieved.</param>
	/// <param name="lpTargetBuffer">A pointer to a buffer that receives the text associated with the console alias.</param>
	/// <param name="TargetBufferLength">The size of the buffer pointed to by lpTargetBuffer, in bytes.</param>
	/// <param name="lpExeName">The name of the executable file.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// DWORD WINAPI GetConsoleAlias( _In_ StrPtrAuto lpSource, _Out_ StrPtrAuto lpTargetBuffer, _In_ DWORD TargetBufferLength, _In_ StrPtrAuto
	// lpExeName );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetConsoleAlias(string lpSource, IntPtr lpTargetBuffer, uint TargetBufferLength, string lpExeName);

	/// <summary>Retrieves all defined console aliases for the specified executable.</summary>
	/// <param name="lpAliasBuffer">
	/// <para>[out] A pointer to a buffer that receives the aliases.</para>
	/// <para>
	/// The format of the data is as follows: Source1=Target1\0Source2=Target2\0... SourceN=TargetN\0, where N is the number of console
	/// aliases defined.
	/// </para>
	/// </param>
	/// <param name="AliasBufferLength">[in] The size of the buffer pointed to by lpAliasBuffer, in bytes.</param>
	/// <param name="lpExeName">[in] The executable file whose aliases are to be retrieved.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	/// <remarks>
	/// <para>To determine the required size for the lpExeName buffer, use the <c>GetConsoleAliasesLength</c> function.</para>
	/// <para>
	/// To compile an application that uses this function, define <c>_WIN32_WINNT</c> as 0x0501 or later. For more information, see
	/// Using the Windows Headers.
	/// </para>
	/// </remarks>
	// https://docs.microsoft.com/en-us/windows/console/getconsolealiases DWORD WINAPI GetConsoleAliases( _Out_ StrPtrAuto lpAliasBuffer,
	// _In_ DWORD AliasBufferLength, _In_ StrPtrAuto lpExeName );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("ConsoleApi3.h", MSDNShortId = "92eefa4e-ffde-4886-afde-5aecf450b425")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetConsoleAliases(StringBuilder lpAliasBuffer, uint AliasBufferLength, string lpExeName);

	/// <summary>Retrieves all defined console aliases for the specified executable.</summary>
	/// <param name="lpAliasBuffer">
	/// <para>[out] A pointer to a buffer that receives the aliases.</para>
	/// <para>
	/// The format of the data is as follows: Source1=Target1\0Source2=Target2\0... SourceN=TargetN\0, where N is the number of console
	/// aliases defined.
	/// </para>
	/// </param>
	/// <param name="AliasBufferLength">[in] The size of the buffer pointed to by lpAliasBuffer, in bytes.</param>
	/// <param name="lpExeName">[in] The executable file whose aliases are to be retrieved.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	/// <remarks>
	/// <para>To determine the required size for the lpExeName buffer, use the <c>GetConsoleAliasesLength</c> function.</para>
	/// <para>
	/// To compile an application that uses this function, define <c>_WIN32_WINNT</c> as 0x0501 or later. For more information, see
	/// Using the Windows Headers.
	/// </para>
	/// </remarks>
	// https://docs.microsoft.com/en-us/windows/console/getconsolealiases DWORD WINAPI GetConsoleAliases( _Out_ StrPtrAuto lpAliasBuffer,
	// _In_ DWORD AliasBufferLength, _In_ StrPtrAuto lpExeName );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("ConsoleApi3.h", MSDNShortId = "92eefa4e-ffde-4886-afde-5aecf450b425")]
	public static extern bool GetConsoleAliases(IntPtr lpAliasBuffer, uint AliasBufferLength, string lpExeName);

	/// <summary>Retrieves all defined console aliases for the specified executable.</summary>
	/// <param name="lpExeName">The executable file whose aliases are to be retrieved.</param>
	/// <returns>The aliases.</returns>
	[PInvokeData("ConsoleApi3.h", MSDNShortId = "92eefa4e-ffde-4886-afde-5aecf450b425")]
	public static string[] GetConsoleAliases(string lpExeName)
	{
		using var buf = new SafeHGlobalHandle((int)GetConsoleAliasesLength(lpExeName) + StringHelper.GetCharSize());
		var ret = GetConsoleAliases(buf, buf.Size, lpExeName);
		if (!ret) Win32Error.ThrowLastError();
		return [.. buf.ToStringEnum()];
	}

	/// <summary>Retrieves the required size for the buffer used by the <c>GetConsoleAliases</c> function.</summary>
	/// <param name="lpExeName">The name of the executable file whose console aliases are to be retrieved.</param>
	/// <returns>The size of the buffer required to store all console aliases defined for this executable file, in bytes.</returns>
	// DWORD WINAPI GetConsoleAliasesLength( _In_ StrPtrAuto lpExeName );
	[DllImport(Lib.Kernel32, SetLastError = false, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	public static extern uint GetConsoleAliasesLength(string lpExeName);

	/// <summary>Retrieves the names of all executable files with console aliases defined.</summary>
	/// <param name="lpExeNameBuffer">A pointer to a buffer that receives the names of the executable files.</param>
	/// <param name="ExeNameBufferLength">The size of the buffer pointed to by lpExeNameBuffer, in bytes.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// DWORD WINAPI GetConsoleAliasExes( _Out_ StrPtrAuto lpExeNameBuffer, _In_ DWORD ExeNameBufferLength );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetConsoleAliasExes(StringBuilder lpExeNameBuffer, uint ExeNameBufferLength);

	/// <summary>Retrieves the names of all executable files with console aliases defined.</summary>
	/// <param name="lpExeNameBuffer">A pointer to a buffer that receives the names of the executable files.</param>
	/// <param name="ExeNameBufferLength">The size of the buffer pointed to by lpExeNameBuffer, in bytes.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// DWORD WINAPI GetConsoleAliasExes( _Out_ StrPtrAuto lpExeNameBuffer, _In_ DWORD ExeNameBufferLength );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetConsoleAliasExes(IntPtr lpExeNameBuffer, uint ExeNameBufferLength);

	/// <summary>Retrieves the names of all executable files with console aliases defined.</summary>
	/// <returns>An array of the executable files.</returns>
	// DWORD WINAPI GetConsoleAliasExes( _Out_ StrPtrAuto lpExeNameBuffer, _In_ DWORD ExeNameBufferLength );
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static string[] GetConsoleAliasExes()
	{
		using var buf = new SafeHGlobalHandle((int)(GetConsoleAliasExesLength() + StringHelper.GetCharSize()));
		var ret = GetConsoleAliasExes(buf, buf.Size);
		// There seems to be a bug in GetConsoleAliasExesLength so this while loop ensures the buffer is large enough
		while (!ret && Win32Error.GetLastError() == Win32Error.ERROR_BUFFER_OVERFLOW)
		{
			buf.Size += 1024;
			ret = GetConsoleAliasExes(buf, buf.Size);
		}
		if (!ret) Win32Error.ThrowLastError();
		return [.. buf.ToStringEnum()];
	}

	/// <summary>Retrieves the required size for the buffer used by the <c>GetConsoleAliasExes</c> function.</summary>
	/// <returns>
	/// The size of the buffer required to store the names of all executable files that have console aliases defined, in bytes.
	/// </returns>
	// DWORD WINAPI GetConsoleAliasExesLength(void);
	[DllImport(Lib.Kernel32, SetLastError = false, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	public static extern uint GetConsoleAliasExesLength();

	/// <summary>
	/// Retrieves the input code page used by the console associated with the calling process. A console uses its input code page to
	/// translate keyboard input into the corresponding character value.
	/// </summary>
	/// <returns>The return value is a code that identifies the code page. For a list of identifiers, see Code Page Identifiers.</returns>
	// UINT WINAPI GetConsoleCP(void);
	[DllImport(Lib.Kernel32, SetLastError = false, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	public static extern uint GetConsoleCP();

	/// <summary>Retrieves information about the size and visibility of the cursor for the specified console screen buffer.</summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpConsoleCursorInfo">
	/// A pointer to a <c>CONSOLE_CURSOR_INFO</c> structure that receives information about the console's cursor.
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI GetConsoleCursorInfo( _In_ HANDLE hConsoleOutput, _Out_ PCONSOLE_CURSOR_INFO lpConsoleCursorInfo );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetConsoleCursorInfo([In] HFILE hConsoleOutput, out CONSOLE_CURSOR_INFO lpConsoleCursorInfo);

	/// <summary>Retrieves the display mode of the current console.</summary>
	/// <param name="lpModeFlags">
	/// <para>The display mode of the console. This parameter can be one or more of the following values.</para>
	/// <para>
	/// <list type="table">
	/// <listheader>
	/// <term>Value</term>
	/// <term>Meaning</term>
	/// </listheader>
	/// <item>
	/// <term>CONSOLE_FULLSCREEN 1</term>
	/// <term>
	/// Full-screen console. The console is in this mode as soon as the window is maximized. At this point, the transition to
	/// full-screen mode can still fail.
	/// </term>
	/// </item>
	/// <item>
	/// <term>CONSOLE_FULLSCREEN_HARDWARE 2</term>
	/// <term>
	/// Full-screen console communicating directly with the video hardware. This mode is set after the console is in CONSOLE_FULLSCREEN
	/// mode to indicate that the transition to full-screen mode has completed.
	/// </term>
	/// </item>
	/// </list>
	/// </para>
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI GetConsoleDisplayMode( _Out_ LPDWORD lpModeFlags );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetConsoleDisplayMode(out GET_CONSOLE_DISPLAY_MODE lpModeFlags);

	/// <summary>Retrieves the size of the font used by the specified console screen buffer.</summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="nFont">
	/// The index of the font whose size is to be retrieved. This index is obtained by calling the <c>GetCurrentConsoleFont</c> function.
	/// </param>
	/// <returns>
	/// <para>
	/// If the function succeeds, the return value is a <c>COORD</c> structure that contains the width and height of each character in
	/// the font, in logical units. The <c>X</c> member contains the width, while the <c>Y</c> member contains the height.
	/// </para>
	/// <para>If the function fails, the width and the height are zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// <para>
	/// To compile an application that uses this function, define <c>_WIN32_WINNT</c> as 0x0500 or later. For more information, see
	/// Using the Windows Headers.
	/// </para>
	/// </returns>
	// COORD WINAPI GetConsoleFontSize( _In_ HANDLE hConsoleOutput, _In_ DWORD nFont );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	public static extern COORD GetConsoleFontSize([In] HFILE hConsoleOutput, uint nFont);

	/// <summary>Retrieves the history settings for the calling process's console.</summary>
	/// <param name="lpConsoleHistoryInfo">
	/// A pointer to a <c>CONSOLE_HISTORY_INFO</c> structure that receives the history settings for the calling process's console.
	/// </param>
	/// <returns>
	/// <para>If the function succeeds the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI GetConsoleHistoryInfo( _Out_ PCONSOLE_HISTORY_INFO lpConsoleHistoryInfo );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetConsoleHistoryInfo(ref CONSOLE_HISTORY_INFO lpConsoleHistoryInfo);

	/// <summary>Retrieves the current input mode of a console's input buffer or the current output mode of a console screen buffer.</summary>
	/// <param name="hConsoleHandle">
	/// [in] A handle to the console input buffer or the console screen buffer. The handle must have the <c>GENERIC_READ</c> access
	/// right. For more information, see Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpMode">
	/// <para>[out] A pointer to a variable that receives the current mode of the specified buffer.</para>
	/// <para>
	/// If the hConsoleHandle parameter is an input handle, the mode can be one or more of the following values. When a console is
	/// created, all input modes except <c>ENABLE_WINDOW_INPUT</c> are enabled by default.
	/// </para>
	/// <list type="table">
	/// <listheader>
	/// <term>Value</term>
	/// <term>Meaning</term>
	/// </listheader>
	/// <item>
	/// <term>ENABLE_ECHO_INPUT 0x0004</term>
	/// <term>
	/// Characters read by the ReadFile or ReadConsole function are written to the active screen buffer as they are read. This mode can
	/// be used only if the ENABLE_LINE_INPUT mode is also enabled.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_INSERT_MODE 0x0020</term>
	/// <term>
	/// When enabled, text entered in a console window will be inserted at the current cursor location and all text following that
	/// location will not be overwritten. When disabled, all following text will be overwritten.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_LINE_INPUT 0x0002</term>
	/// <term>
	/// The ReadFile or ReadConsole function returns only when a carriage return character is read. If this mode is disabled, the
	/// functions return when one or more characters are available.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_MOUSE_INPUT 0x0010</term>
	/// <term>
	/// If the mouse pointer is within the borders of the console window and the window has the keyboard focus, mouse events generated
	/// by mouse movement and button presses are placed in the input buffer. These events are discarded by ReadFile or ReadConsole, even
	/// when this mode is enabled.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_PROCESSED_INPUT 0x0001</term>
	/// <term>
	/// CTRL+C is processed by the system and is not placed in the input buffer. If the input buffer is being read by ReadFile or
	/// ReadConsole, other control keys are processed by the system and are not returned in the ReadFile or ReadConsole buffer. If the
	/// ENABLE_LINE_INPUT mode is also enabled, backspace, carriage return, and line feed characters are handled by the system.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_QUICK_EDIT_MODE 0x0040</term>
	/// <term>
	/// This flag enables the user to use the mouse to select and edit text. To enable this mode, use . To disable this mode, use
	/// ENABLE_EXTENDED_FLAGS without this flag.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_WINDOW_INPUT 0x0008</term>
	/// <term>
	/// User interactions that change the size of the console screen buffer are reported in the console's input buffer. Information
	/// about these events can be read from the input buffer by applications using the ReadConsoleInput function, but not by those using
	/// ReadFile or ReadConsole.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_VIRTUAL_TERMINAL_INPUT 0x0200</term>
	/// <term>
	/// Setting this flag directs the Virtual Terminal processing engine to convert user input received by the console window into
	/// Console Virtual Terminal Sequences that can be retrieved by a supporting application through WriteFile or WriteConsole
	/// functions. The typical usage of this flag is intended in conjunction with ENABLE_VIRTUAL_TERMINAL_PROCESSING on the output
	/// handle to connect to an application that communicates exclusively via virtual terminal sequences.
	/// </term>
	/// </item>
	/// </list>
	/// <para>
	/// If the hConsoleHandle parameter is a screen buffer handle, the mode can be one or more of the following values. When a screen
	/// buffer is created, both output modes are enabled by default.
	/// </para>
	/// <list type="table">
	/// <listheader>
	/// <term>Value</term>
	/// <term>Meaning</term>
	/// </listheader>
	/// <item>
	/// <term>ENABLE_PROCESSED_OUTPUT 0x0001</term>
	/// <term>
	/// Characters written by the WriteFile or WriteConsole function or echoed by the ReadFile or ReadConsole function are parsed for
	/// ASCII control sequences, and the correct action is performed. Backspace, tab, bell, carriage return, and line feed characters
	/// are processed.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_WRAP_AT_EOL_OUTPUT 0x0002</term>
	/// <term>
	/// When writing with WriteFile or WriteConsole or echoing with ReadFile or ReadConsole, the cursor moves to the beginning of the
	/// next row when it reaches the end of the current row. This causes the rows displayed in the console window to scroll up
	/// automatically when the cursor advances beyond the last row in the window. It also causes the contents of the console screen
	/// buffer to scroll up (discarding the top row of the console screen buffer) when the cursor advances beyond the last row in the
	/// console screen buffer. If this mode is disabled, the last character in the row is overwritten with any subsequent characters.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_VIRTUAL_TERMINAL_PROCESSING 0x0004</term>
	/// <term>
	/// When writing with WriteFile or WriteConsole, characters are parsed for VT100 and similar control character sequences that
	/// control cursor movement, color/font mode, and other operations that can also be performed via the existing Console APIs. For
	/// more information, see Console Virtual Terminal Sequences.
	/// </term>
	/// </item>
	/// <item>
	/// <term>DISABLE_NEWLINE_AUTO_RETURN 0x0008</term>
	/// <term>
	/// When writing with WriteFile or WriteConsole, this adds an additional state to end-of-line wrapping that can delay the cursor
	/// move and buffer scroll operations. Normally when ENABLE_WRAP_AT_EOL_OUTPUT is set and text reaches the end of the line, the
	/// cursor will immediately move to the next line and the contents of the buffer will scroll up by one line. In contrast with this
	/// flag set, the scroll operation and cursor move is delayed until the next character arrives. The written character will be
	/// printed in the final position on the line and the cursor will remain above this character as if ENABLE_WRAP_AT_EOL_OUTPUT was
	/// off, but the next printable character will be printed as if ENABLE_WRAP_AT_EOL_OUTPUT is on. No overwrite will occur.
	/// Specifically, the cursor quickly advances down to the following line, a scroll is performed if necessary, the character is
	/// printed, and the cursor advances one more position. The typical usage of this flag is intended in conjunction with setting
	/// ENABLE_VIRTUAL_TERMINAL_PROCESSING to better emulate a terminal emulator where writing the final character on the screen (in the
	/// bottom right corner) without triggering an immediate scroll is the desired behavior.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_LVB_GRID_WORLDWIDE 0x0010</term>
	/// <term>
	/// The APIs for writing character attributes including WriteConsoleOutput and WriteConsoleOutputAttribute allow the usage of flags
	/// from character attributes to adjust the color of the foreground and background of text. Additionally, a range of DBCS flags was
	/// specified with the COMMON_LVB prefix. Historically, these flags only functioned in DBCS code pages for Chinese, Japanese, and
	/// Korean languages. With exception of the leading byte and trailing byte flags, the remaining flags describing line drawing and
	/// reverse video (swap foreground and background colors) can be useful for other languages to emphasize portions of output. With
	/// exception of the leading byte and trailing byte flags, the remaining flags describing line drawing and reverse video (swap
	/// foreground and background colors) can be useful for other languages to emphasize portions of output. Setting this console mode
	/// flag will allow these attributes to be used in every code page on every language. It is off by default to maintain compatibility
	/// with known applications that have historically taken advantage of the console ignoring these flags on non-CJK machines to store
	/// bits in these fields for their own purposes or by accident. Note that using the ENABLE_VIRTUAL_TERMINAL_PROCESSING mode can
	/// result in LVB grid and reverse video flags being set while this flag is still off if the attached application requests
	/// underlining or inverse video via Console Virtual Terminal Sequences.
	/// </term>
	/// </item>
	/// </list>
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	/// <remarks>
	/// <para>
	/// A console consists of an input buffer and one or more screen buffers. The mode of a console buffer determines how the console
	/// behaves during input or output (I/O) operations. One set of flag constants is used with input handles, and another set is used
	/// with screen buffer (output) handles. Setting the output modes of one screen buffer does not affect the output modes of other
	/// screen buffers.
	/// </para>
	/// <para>
	/// The <c>ENABLE_LINE_INPUT</c> and <c>ENABLE_ECHO_INPUT</c> modes only affect processes that use <c>ReadFile</c> or
	/// <c>ReadConsole</c> to read from the console's input buffer. Similarly, the <c>ENABLE_PROCESSED_INPUT</c> mode primarily affects
	/// <c>ReadFile</c> and <c>ReadConsole</c> users, except that it also determines whether CTRL+C input is reported in the input
	/// buffer (to be read by the <c>ReadConsoleInput</c> function) or is passed to a function defined by the application.
	/// </para>
	/// <para>
	/// The <c>ENABLE_WINDOW_INPUT</c> and <c>ENABLE_MOUSE_INPUT</c> modes determine whether user interactions involving window resizing
	/// and mouse actions are reported in the input buffer or discarded. These events can be read by <c>ReadConsoleInput</c>, but they
	/// are always filtered by <c>ReadFile</c> and <c>ReadConsole</c>.
	/// </para>
	/// <para>
	/// The <c>ENABLE_PROCESSED_OUTPUT</c> and <c>ENABLE_WRAP_AT_EOL_OUTPUT</c> modes only affect processes using <c>ReadFile</c> or
	/// <c>ReadConsole</c> and <c>WriteFile</c> or <c>WriteConsole</c>.
	/// </para>
	/// <para>To change a console's I/O modes, call <c>SetConsoleMode</c> function.</para>
	/// </remarks>
	// https://docs.microsoft.com/en-us/windows/console/getconsolemode BOOL WINAPI GetConsoleMode( _In_ HANDLE hConsoleHandle, _Out_
	// LPDWORD lpMode );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("ConsoleApi.h", MSDNShortId = "49adf618-196d-4490-93ca-cd177807f58e")]
	public static extern bool GetConsoleMode([In] HFILE hConsoleHandle, out CONSOLE_INPUT_MODE lpMode);

	/// <summary>Retrieves the current input mode of a console's input buffer or the current output mode of a console screen buffer.</summary>
	/// <param name="hConsoleHandle">
	/// [in] A handle to the console input buffer or the console screen buffer. The handle must have the <c>GENERIC_READ</c> access
	/// right. For more information, see Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpMode">
	/// <para>[out] A pointer to a variable that receives the current mode of the specified buffer.</para>
	/// <para>
	/// If the hConsoleHandle parameter is an input handle, the mode can be one or more of the following values. When a console is
	/// created, all input modes except <c>ENABLE_WINDOW_INPUT</c> are enabled by default.
	/// </para>
	/// <list type="table">
	/// <listheader>
	/// <term>Value</term>
	/// <term>Meaning</term>
	/// </listheader>
	/// <item>
	/// <term>ENABLE_ECHO_INPUT 0x0004</term>
	/// <term>
	/// Characters read by the ReadFile or ReadConsole function are written to the active screen buffer as they are read. This mode can
	/// be used only if the ENABLE_LINE_INPUT mode is also enabled.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_INSERT_MODE 0x0020</term>
	/// <term>
	/// When enabled, text entered in a console window will be inserted at the current cursor location and all text following that
	/// location will not be overwritten. When disabled, all following text will be overwritten.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_LINE_INPUT 0x0002</term>
	/// <term>
	/// The ReadFile or ReadConsole function returns only when a carriage return character is read. If this mode is disabled, the
	/// functions return when one or more characters are available.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_MOUSE_INPUT 0x0010</term>
	/// <term>
	/// If the mouse pointer is within the borders of the console window and the window has the keyboard focus, mouse events generated
	/// by mouse movement and button presses are placed in the input buffer. These events are discarded by ReadFile or ReadConsole, even
	/// when this mode is enabled.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_PROCESSED_INPUT 0x0001</term>
	/// <term>
	/// CTRL+C is processed by the system and is not placed in the input buffer. If the input buffer is being read by ReadFile or
	/// ReadConsole, other control keys are processed by the system and are not returned in the ReadFile or ReadConsole buffer. If the
	/// ENABLE_LINE_INPUT mode is also enabled, backspace, carriage return, and line feed characters are handled by the system.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_QUICK_EDIT_MODE 0x0040</term>
	/// <term>
	/// This flag enables the user to use the mouse to select and edit text. To enable this mode, use . To disable this mode, use
	/// ENABLE_EXTENDED_FLAGS without this flag.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_WINDOW_INPUT 0x0008</term>
	/// <term>
	/// User interactions that change the size of the console screen buffer are reported in the console's input buffer. Information
	/// about these events can be read from the input buffer by applications using the ReadConsoleInput function, but not by those using
	/// ReadFile or ReadConsole.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_VIRTUAL_TERMINAL_INPUT 0x0200</term>
	/// <term>
	/// Setting this flag directs the Virtual Terminal processing engine to convert user input received by the console window into
	/// Console Virtual Terminal Sequences that can be retrieved by a supporting application through WriteFile or WriteConsole
	/// functions. The typical usage of this flag is intended in conjunction with ENABLE_VIRTUAL_TERMINAL_PROCESSING on the output
	/// handle to connect to an application that communicates exclusively via virtual terminal sequences.
	/// </term>
	/// </item>
	/// </list>
	/// <para>
	/// If the hConsoleHandle parameter is a screen buffer handle, the mode can be one or more of the following values. When a screen
	/// buffer is created, both output modes are enabled by default.
	/// </para>
	/// <list type="table">
	/// <listheader>
	/// <term>Value</term>
	/// <term>Meaning</term>
	/// </listheader>
	/// <item>
	/// <term>ENABLE_PROCESSED_OUTPUT 0x0001</term>
	/// <term>
	/// Characters written by the WriteFile or WriteConsole function or echoed by the ReadFile or ReadConsole function are parsed for
	/// ASCII control sequences, and the correct action is performed. Backspace, tab, bell, carriage return, and line feed characters
	/// are processed.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_WRAP_AT_EOL_OUTPUT 0x0002</term>
	/// <term>
	/// When writing with WriteFile or WriteConsole or echoing with ReadFile or ReadConsole, the cursor moves to the beginning of the
	/// next row when it reaches the end of the current row. This causes the rows displayed in the console window to scroll up
	/// automatically when the cursor advances beyond the last row in the window. It also causes the contents of the console screen
	/// buffer to scroll up (discarding the top row of the console screen buffer) when the cursor advances beyond the last row in the
	/// console screen buffer. If this mode is disabled, the last character in the row is overwritten with any subsequent characters.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_VIRTUAL_TERMINAL_PROCESSING 0x0004</term>
	/// <term>
	/// When writing with WriteFile or WriteConsole, characters are parsed for VT100 and similar control character sequences that
	/// control cursor movement, color/font mode, and other operations that can also be performed via the existing Console APIs. For
	/// more information, see Console Virtual Terminal Sequences.
	/// </term>
	/// </item>
	/// <item>
	/// <term>DISABLE_NEWLINE_AUTO_RETURN 0x0008</term>
	/// <term>
	/// When writing with WriteFile or WriteConsole, this adds an additional state to end-of-line wrapping that can delay the cursor
	/// move and buffer scroll operations. Normally when ENABLE_WRAP_AT_EOL_OUTPUT is set and text reaches the end of the line, the
	/// cursor will immediately move to the next line and the contents of the buffer will scroll up by one line. In contrast with this
	/// flag set, the scroll operation and cursor move is delayed until the next character arrives. The written character will be
	/// printed in the final position on the line and the cursor will remain above this character as if ENABLE_WRAP_AT_EOL_OUTPUT was
	/// off, but the next printable character will be printed as if ENABLE_WRAP_AT_EOL_OUTPUT is on. No overwrite will occur.
	/// Specifically, the cursor quickly advances down to the following line, a scroll is performed if necessary, the character is
	/// printed, and the cursor advances one more position. The typical usage of this flag is intended in conjunction with setting
	/// ENABLE_VIRTUAL_TERMINAL_PROCESSING to better emulate a terminal emulator where writing the final character on the screen (in the
	/// bottom right corner) without triggering an immediate scroll is the desired behavior.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_LVB_GRID_WORLDWIDE 0x0010</term>
	/// <term>
	/// The APIs for writing character attributes including WriteConsoleOutput and WriteConsoleOutputAttribute allow the usage of flags
	/// from character attributes to adjust the color of the foreground and background of text. Additionally, a range of DBCS flags was
	/// specified with the COMMON_LVB prefix. Historically, these flags only functioned in DBCS code pages for Chinese, Japanese, and
	/// Korean languages. With exception of the leading byte and trailing byte flags, the remaining flags describing line drawing and
	/// reverse video (swap foreground and background colors) can be useful for other languages to emphasize portions of output. With
	/// exception of the leading byte and trailing byte flags, the remaining flags describing line drawing and reverse video (swap
	/// foreground and background colors) can be useful for other languages to emphasize portions of output. Setting this console mode
	/// flag will allow these attributes to be used in every code page on every language. It is off by default to maintain compatibility
	/// with known applications that have historically taken advantage of the console ignoring these flags on non-CJK machines to store
	/// bits in these fields for their own purposes or by accident. Note that using the ENABLE_VIRTUAL_TERMINAL_PROCESSING mode can
	/// result in LVB grid and reverse video flags being set while this flag is still off if the attached application requests
	/// underlining or inverse video via Console Virtual Terminal Sequences.
	/// </term>
	/// </item>
	/// </list>
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	/// <remarks>
	/// <para>
	/// A console consists of an input buffer and one or more screen buffers. The mode of a console buffer determines how the console
	/// behaves during input or output (I/O) operations. One set of flag constants is used with input handles, and another set is used
	/// with screen buffer (output) handles. Setting the output modes of one screen buffer does not affect the output modes of other
	/// screen buffers.
	/// </para>
	/// <para>
	/// The <c>ENABLE_LINE_INPUT</c> and <c>ENABLE_ECHO_INPUT</c> modes only affect processes that use <c>ReadFile</c> or
	/// <c>ReadConsole</c> to read from the console's input buffer. Similarly, the <c>ENABLE_PROCESSED_INPUT</c> mode primarily affects
	/// <c>ReadFile</c> and <c>ReadConsole</c> users, except that it also determines whether CTRL+C input is reported in the input
	/// buffer (to be read by the <c>ReadConsoleInput</c> function) or is passed to a function defined by the application.
	/// </para>
	/// <para>
	/// The <c>ENABLE_WINDOW_INPUT</c> and <c>ENABLE_MOUSE_INPUT</c> modes determine whether user interactions involving window resizing
	/// and mouse actions are reported in the input buffer or discarded. These events can be read by <c>ReadConsoleInput</c>, but they
	/// are always filtered by <c>ReadFile</c> and <c>ReadConsole</c>.
	/// </para>
	/// <para>
	/// The <c>ENABLE_PROCESSED_OUTPUT</c> and <c>ENABLE_WRAP_AT_EOL_OUTPUT</c> modes only affect processes using <c>ReadFile</c> or
	/// <c>ReadConsole</c> and <c>WriteFile</c> or <c>WriteConsole</c>.
	/// </para>
	/// <para>To change a console's I/O modes, call <c>SetConsoleMode</c> function.</para>
	/// </remarks>
	// https://docs.microsoft.com/en-us/windows/console/getconsolemode BOOL WINAPI GetConsoleMode( _In_ HANDLE hConsoleHandle, _Out_
	// LPDWORD lpMode );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("ConsoleApi.h", MSDNShortId = "49adf618-196d-4490-93ca-cd177807f58e")]
	public static extern bool GetConsoleMode([In] HFILE hConsoleHandle, out CONSOLE_OUTPUT_MODE lpMode);

	/// <summary>Retrieves the original title for the current console window.</summary>
	/// <param name="lpConsoleTitle">
	/// <para>A pointer to a buffer that receives a null-terminated string containing the original title.</para>
	/// <para>
	/// The storage for this buffer is allocated from a shared heap for the process that is 64 KB in size. The maximum size of the
	/// buffer will depend on heap usage.
	/// </para>
	/// </param>
	/// <param name="nSize">The size of the lpConsoleTitle buffer, in characters.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is the length of the string copied to the buffer, in characters.</para>
	/// <para>If the buffer is not large enough to store the title, the return value is zero and <c>GetLastError</c> returns <c>ERROR_SUCCESS</c>.</para>
	/// <para>If the function fails, the return value is zero and <c>GetLastError</c> returns the error code.</para>
	/// </returns>
	// DWORD WINAPI GetConsoleOriginalTitle( _Out_ StrPtrAuto lpConsoleTitle, _In_ DWORD nSize );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	public static extern uint GetConsoleOriginalTitle([SizeDef(nameof(nSize), SizingMethod.Guess)] StringBuilder lpConsoleTitle, uint nSize);

	/// <summary>Retrieves the original title for the current console window.</summary>
	/// <param name="lpConsoleTitle">
	/// <para>A pointer to a buffer that receives a null-terminated string containing the original title.</para>
	/// <para>
	/// The storage for this buffer is allocated from a shared heap for the process that is 64 KB in size. The maximum size of the
	/// buffer will depend on heap usage.
	/// </para>
	/// </param>
	/// <param name="nSize">The size of the lpConsoleTitle buffer, in characters.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is the length of the string copied to the buffer, in characters.</para>
	/// <para>If the buffer is not large enough to store the title, the return value is zero and <c>GetLastError</c> returns <c>ERROR_SUCCESS</c>.</para>
	/// <para>If the function fails, the return value is zero and <c>GetLastError</c> returns the error code.</para>
	/// </returns>
	// DWORD WINAPI GetConsoleOriginalTitle( _Out_ StrPtrAuto lpConsoleTitle, _In_ DWORD nSize );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	public static extern uint GetConsoleOriginalTitle(IntPtr lpConsoleTitle, uint nSize);

	/// <summary>
	/// Retrieves the output code page used by the console associated with the calling process. A console uses its output code page to
	/// translate the character values written by the various output functions into the images displayed in the console window.
	/// </summary>
	/// <returns>The return value is a code that identifies the code page. For a list of identifiers, see Code Page Identifiers.</returns>
	// UINT WINAPI GetConsoleOutputCP(void);
	[DllImport(Lib.Kernel32, SetLastError = false, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	public static extern uint GetConsoleOutputCP();

	/// <summary>Retrieves a list of the processes attached to the current console.</summary>
	/// <param name="lpdwProcessList">
	/// <para>A pointer to a buffer that receives an array of process identifiers upon success.</para>
	/// <para>
	/// The storage for this buffer is allocated from a shared heap for the process that is 64 KB in size. The maximum size of the
	/// buffer will depend on heap usage.
	/// </para>
	/// </param>
	/// <param name="dwProcessCount">The maximum number of process identifiers that can be stored in the lpdwProcessList buffer.</param>
	/// <returns>
	/// <para>
	/// If the function succeeds, the return value is less than or equal to dwProcessCount and represents the number of process
	/// identifiers stored in the lpdwProcessList buffer.
	/// </para>
	/// <para>
	/// If the buffer is too small to hold all the valid process identifiers, the return value is the required number of array elements.
	/// The function will have stored no identifiers in the buffer. In this situation, use the return value to allocate a buffer that is
	/// large enough to store the entire list and call the function again.
	/// </para>
	/// <para>
	/// If the return value is zero, the function has failed, because every console has at least one process associated with it. To get
	/// extended error information, call <c>GetLastError</c>.
	/// </para>
	/// </returns>
	// DWORD WINAPI GetConsoleProcessList( _Out_ LPDWORD lpdwProcessList, _In_ DWORD dwProcessCount );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[SuppressAutoGen]
	public static extern uint GetConsoleProcessList([Out, MarshalAs(UnmanagedType.LPArray), SizeDef(nameof(dwProcessCount), SizingMethod.QueryResultInReturn)] uint[] lpdwProcessList, uint dwProcessCount);

	/// <summary>Retrieves a list of the processes attached to the current console.</summary>
	/// <returns>An array of process identifiers upon success.</returns>
	public static uint[] GetConsoleProcessList()
	{
		uint c = 8U, cnt;
		uint[] output;
		do
		{
			cnt = c;
			output = new uint[cnt];
			c = GetConsoleProcessList(output, cnt);
		} while (c > cnt);
		Array.Resize(ref output, (int)c);
		return output;
	}

	/// <summary>Retrieves information about the specified console screen buffer.</summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpConsoleScreenBufferInfo">
	/// A pointer to a <c>CONSOLE_SCREEN_BUFFER_INFO</c> structure that receives the console screen buffer information.
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI GetConsoleScreenBufferInfo( _In_ HANDLE hConsoleOutput, _Out_ PCONSOLE_SCREEN_BUFFER_INFO lpConsoleScreenBufferInfo );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetConsoleScreenBufferInfo([In] HFILE hConsoleOutput, out CONSOLE_SCREEN_BUFFER_INFO lpConsoleScreenBufferInfo);

	/// <summary>Retrieves extended information about the specified console screen buffer.</summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpConsoleScreenBufferInfoEx">
	/// A <c>CONSOLE_SCREEN_BUFFER_INFOEX</c> structure that receives the requested console screen buffer information.
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI GetConsoleScreenBufferInfoEx( _In_ HANDLE hConsoleOutput, _Out_ PCONSOLE_SCREEN_BUFFER_INFOEX
	// lpConsoleScreenBufferInfoEx );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetConsoleScreenBufferInfoEx([In] HFILE hConsoleOutput, ref CONSOLE_SCREEN_BUFFER_INFOEX lpConsoleScreenBufferInfoEx);

	/// <summary>Retrieves information about the current console selection.</summary>
	/// <param name="lpConsoleSelectionInfo">A pointer to a <c>CONSOLE_SELECTION_INFO</c> structure that receives the selection information.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI GetConsoleSelectionInfo( _Out_ PCONSOLE_SELECTION_INFO lpConsoleSelectionInfo );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetConsoleSelectionInfo(out CONSOLE_SELECTION_INFO lpConsoleSelectionInfo);

	/// <summary>Retrieves the title for the current console window.</summary>
	/// <param name="lpConsoleTitle">
	/// <para>
	/// A pointer to a buffer that receives a null-terminated string containing the title. If the buffer is too small to store the
	/// title, the function stores as many characters of the title as will fit in the buffer, ending with a null terminator.
	/// </para>
	/// <para>
	/// The storage for this buffer is allocated from a shared heap for the process that is 64 KB in size. The maximum size of the
	/// buffer will depend on heap usage.
	/// </para>
	/// </param>
	/// <param name="nSize">The size of the buffer pointed to by the lpConsoleTitle parameter, in characters.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is the length of the console window's title, in characters.</para>
	/// <para>If the function fails, the return value is zero and <c>GetLastError</c> returns the error code.</para>
	/// </returns>
	// DWORD WINAPI GetConsoleTitle( _Out_ StrPtrAuto lpConsoleTitle, _In_ DWORD nSize );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	public static extern uint GetConsoleTitle([SizeDef(nameof(nSize), SizingMethod.QueryResultInReturn)] StringBuilder? lpConsoleTitle, uint nSize);

	/// <summary>Retrieves the title for the current console window.</summary>
	/// <param name="lpConsoleTitle">
	/// <para>
	/// A pointer to a buffer that receives a null-terminated string containing the title. If the buffer is too small to store the
	/// title, the function stores as many characters of the title as will fit in the buffer, ending with a null terminator.
	/// </para>
	/// <para>
	/// The storage for this buffer is allocated from a shared heap for the process that is 64 KB in size. The maximum size of the
	/// buffer will depend on heap usage.
	/// </para>
	/// </param>
	/// <param name="nSize">The size of the buffer pointed to by the lpConsoleTitle parameter, in characters.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is the length of the console window's title, in characters.</para>
	/// <para>If the function fails, the return value is zero and <c>GetLastError</c> returns the error code.</para>
	/// </returns>
	// DWORD WINAPI GetConsoleTitle( _Out_ StrPtrAuto lpConsoleTitle, _In_ DWORD nSize );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	public static extern uint GetConsoleTitle(IntPtr lpConsoleTitle, uint nSize);

	/// <summary>Retrieves the window handle used by the console associated with the calling process.</summary>
	/// <returns>
	/// The return value is a handle to the window used by the console associated with the calling process or <c>NULL</c> if there is no
	/// such associated console.
	/// </returns>
	// HWND WINAPI GetConsoleWindow(void);
	[DllImport(Lib.Kernel32, SetLastError = false, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	public static extern HWND GetConsoleWindow();

	/// <summary>Retrieves information about the current console font.</summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="bMaximumWindow">
	/// If this parameter is <c>TRUE</c>, font information is retrieved for the maximum window size. If this parameter is <c>FALSE</c>,
	/// font information is retrieved for the current window size.
	/// </param>
	/// <param name="lpConsoleCurrentFont">A pointer to a <c>CONSOLE_FONT_INFO</c> structure that receives the requested font information.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI GetCurrentConsoleFont( _In_ HANDLE hConsoleOutput, _In_ BOOL bMaximumWindow, _Out_ PCONSOLE_FONT_INFO
	// lpConsoleCurrentFont );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetCurrentConsoleFont([In] HFILE hConsoleOutput, [MarshalAs(UnmanagedType.Bool)] bool bMaximumWindow, out CONSOLE_FONT_INFO lpConsoleCurrentFont);

	/// <summary>Retrieves extended information about the current console font.</summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="bMaximumWindow">
	/// If this parameter is <c>TRUE</c>, font information is retrieved for the maximum window size. If this parameter is <c>FALSE</c>,
	/// font information is retrieved for the current window size.
	/// </param>
	/// <param name="lpConsoleCurrentFontEx">A pointer to a <c>CONSOLE_FONT_INFOEX</c> structure that receives the requested font information.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI GetCurrentConsoleFontEx( _In_ HANDLE hConsoleOutput, _In_ BOOL bMaximumWindow, _Out_ PCONSOLE_FONT_INFOEX
	// lpConsoleCurrentFontEx );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	public static extern bool GetCurrentConsoleFontEx([In] HFILE hConsoleOutput, [MarshalAs(UnmanagedType.Bool)] bool bMaximumWindow, ref CONSOLE_FONT_INFOEX lpConsoleCurrentFontEx);

	/// <summary>Gets the foreground console color from a <see cref="CHARACTER_ATTRIBUTE"/> value.</summary>
	/// <param name="ca">The <c>CHARACTER_ATTRIBUTE</c> value.</param>
	/// <returns>The extracted foreground console color.</returns>
	public static ConsoleColor GetForegroundColor(this CHARACTER_ATTRIBUTE ca) => (ConsoleColor)((ushort)ca & 0x000F);

	/// <summary>Retrieves the size of the largest possible console window, based on the current font and the size of the display.</summary>
	/// <param name="hConsoleOutput">A handle to the console screen buffer.</param>
	/// <returns>
	/// <para>
	/// If the function succeeds, the return value is a <c>COORD</c> structure that specifies the number of character cell rows (
	/// <c>X</c> member) and columns ( <c>Y</c> member) in the largest possible console window. Otherwise, the members of the structure
	/// are zero.
	/// </para>
	/// <para>To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// COORD WINAPI GetLargestConsoleWindowSize( _In_ HANDLE hConsoleOutput );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	public static extern COORD GetLargestConsoleWindowSize([In] HFILE hConsoleOutput);

	/// <summary>Retrieves the number of unread input records in the console's input buffer.</summary>
	/// <param name="hConsoleInput">
	/// A handle to the console input buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpcNumberOfEvents">
	/// A pointer to a variable that receives the number of unread input records in the console's input buffer.
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI GetNumberOfConsoleInputEvents( _In_ HANDLE hConsoleInput, _Out_ LPDWORD lpcNumberOfEvents );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetNumberOfConsoleInputEvents([In] HFILE hConsoleInput, out uint lpcNumberOfEvents);

	/// <summary>Retrieves the number of buttons on the mouse used by the current console.</summary>
	/// <param name="lpNumberOfMouseButtons">A pointer to a variable that receives the number of mouse buttons.</param>
	/// <returns>
	/// If the function succeeds, the return value is nonzero. If the function fails, the return value is zero.To get extended error
	/// information, call GetLastError.
	/// </returns>
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetNumberOfConsoleMouseButtons(out uint lpNumberOfMouseButtons);

	/// <summary>Reads data from the specified console input buffer without removing it from the buffer.</summary>
	/// <param name="hConsoleInput">
	/// A handle to the console input buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpBuffer">
	/// <para>A pointer to an array of <c>INPUT_RECORD</c> structures that receives the input buffer data.</para>
	/// <para>
	/// The storage for this buffer is allocated from a shared heap for the process that is 64 KB in size. The maximum size of the
	/// buffer will depend on heap usage.
	/// </para>
	/// </param>
	/// <param name="nLength">The size of the array pointed to by the lpBuffer parameter, in array elements.</param>
	/// <param name="lpNumberOfEventsRead">A pointer to a variable that receives the number of input records read.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI PeekConsoleInput( _In_ HANDLE hConsoleInput, _Out_ PINPUT_RECORD lpBuffer, _In_ DWORD nLength, _Out_ LPDWORD
	// lpNumberOfEventsRead );
	[DllImport(Lib.Kernel32, SetLastError = true, EntryPoint = "PeekConsoleInputW", CharSet = CharSet.Unicode)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool PeekConsoleInput([In] HFILE hConsoleInput, [In, Out, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] INPUT_RECORD[] lpBuffer,
		uint nLength, out uint lpNumberOfEventsRead);

	/// <summary>Reads character input from the console input buffer and removes it from the buffer.</summary>
	/// <param name="hConsoleInput">
	/// A handle to the console input buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpBuffer">
	/// <para>A pointer to a buffer that receives the data read from the console input buffer.</para>
	/// <para>
	/// The storage for this buffer is allocated from a shared heap for the process that is 64 KB in size. The maximum size of the
	/// buffer will depend on heap usage.
	/// </para>
	/// </param>
	/// <param name="nNumberOfCharsToRead">
	/// The number of characters to be read. The size of the buffer pointed to by the lpBuffer parameter should be at least bytes.
	/// </param>
	/// <param name="lpNumberOfCharsRead">A pointer to a variable that receives the number of characters actually read.</param>
	/// <param name="pInputControl">
	/// <para>
	/// A pointer to a <c>CONSOLE_READCONSOLE_CONTROL</c> structure that specifies a control character to signal the end of the read
	/// operation. This parameter can be <c>NULL</c>.
	/// </para>
	/// <para>This parameter requires Unicode input by default. For ANSI mode, set this parameter to <c>NULL</c>.</para>
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI ReadConsole( _In_ HANDLE hConsoleInput, _Out_ LPVOID lpBuffer, _In_ DWORD nNumberOfCharsToRead, _Out_ LPDWORD
	// lpNumberOfCharsRead, _In_opt_ LPVOID pInputControl );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool ReadConsole([In] HFILE hConsoleInput, [SizeDef(nameof(nNumberOfCharsToRead))] StringBuilder lpBuffer,
		uint nNumberOfCharsToRead, out uint lpNumberOfCharsRead, IntPtr pInputControl = default);

	/// <summary>Reads character input from the console input buffer and removes it from the buffer.</summary>
	/// <param name="hConsoleInput">
	/// A handle to the console input buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpBuffer">
	/// <para>A pointer to a buffer that receives the data read from the console input buffer.</para>
	/// <para>
	/// The storage for this buffer is allocated from a shared heap for the process that is 64 KB in size. The maximum size of the
	/// buffer will depend on heap usage.
	/// </para>
	/// </param>
	/// <param name="nNumberOfCharsToRead">
	/// The number of characters to be read. The size of the buffer pointed to by the lpBuffer parameter should be at least bytes.
	/// </param>
	/// <param name="lpNumberOfCharsRead">A pointer to a variable that receives the number of characters actually read.</param>
	/// <param name="pInputControl">
	/// <para>
	/// A pointer to a <c>CONSOLE_READCONSOLE_CONTROL</c> structure that specifies a control character to signal the end of the read
	/// operation. This parameter can be <c>NULL</c>.
	/// </para>
	/// <para>This parameter requires Unicode input by default. For ANSI mode, set this parameter to <c>NULL</c>.</para>
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI ReadConsole( _In_ HANDLE hConsoleInput, _Out_ LPVOID lpBuffer, _In_ DWORD nNumberOfCharsToRead, _Out_ LPDWORD
	// lpNumberOfCharsRead, _In_opt_ LPVOID pInputControl );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool ReadConsole([In] HFILE hConsoleInput, [SizeDef(nameof(nNumberOfCharsToRead))] StringBuilder lpBuffer,
		uint nNumberOfCharsToRead, out uint lpNumberOfCharsRead, in CONSOLE_READCONSOLE_CONTROL pInputControl);

	/// <summary>Reads character input from the console input buffer and removes it from the buffer.</summary>
	/// <param name="hConsoleInput">
	/// A handle to the console input buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpBuffer">
	/// <para>A pointer to a buffer that receives the data read from the console input buffer.</para>
	/// <para>
	/// The storage for this buffer is allocated from a shared heap for the process that is 64 KB in size. The maximum size of the
	/// buffer will depend on heap usage.
	/// </para>
	/// </param>
	/// <param name="nNumberOfCharsToRead">
	/// The number of characters to be read. The size of the buffer pointed to by the lpBuffer parameter should be at least bytes.
	/// </param>
	/// <param name="lpNumberOfCharsRead">A pointer to a variable that receives the number of characters actually read.</param>
	/// <param name="pInputControl">
	/// <para>
	/// A pointer to a <c>CONSOLE_READCONSOLE_CONTROL</c> structure that specifies a control character to signal the end of the read
	/// operation. This parameter can be <c>NULL</c>.
	/// </para>
	/// <para>This parameter requires Unicode input by default. For ANSI mode, set this parameter to <c>NULL</c>.</para>
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI ReadConsole( _In_ HANDLE hConsoleInput, _Out_ LPVOID lpBuffer, _In_ DWORD nNumberOfCharsToRead, _Out_ LPDWORD
	// lpNumberOfCharsRead, _In_opt_ LPVOID pInputControl );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool ReadConsole([In] HFILE hConsoleInput, IntPtr lpBuffer, uint nNumberOfCharsToRead, out uint lpNumberOfCharsRead, IntPtr pInputControl = default);

	/// <summary>Reads character input from the console input buffer and removes it from the buffer.</summary>
	/// <param name="hConsoleInput">
	/// A handle to the console input buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpBuffer">
	/// <para>A pointer to a buffer that receives the data read from the console input buffer.</para>
	/// <para>
	/// The storage for this buffer is allocated from a shared heap for the process that is 64 KB in size. The maximum size of the
	/// buffer will depend on heap usage.
	/// </para>
	/// </param>
	/// <param name="nNumberOfCharsToRead">
	/// The number of characters to be read. The size of the buffer pointed to by the lpBuffer parameter should be at least bytes.
	/// </param>
	/// <param name="lpNumberOfCharsRead">A pointer to a variable that receives the number of characters actually read.</param>
	/// <param name="pInputControl">
	/// <para>
	/// A pointer to a <c>CONSOLE_READCONSOLE_CONTROL</c> structure that specifies a control character to signal the end of the read
	/// operation. This parameter can be <c>NULL</c>.
	/// </para>
	/// <para>This parameter requires Unicode input by default. For ANSI mode, set this parameter to <c>NULL</c>.</para>
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI ReadConsole( _In_ HANDLE hConsoleInput, _Out_ LPVOID lpBuffer, _In_ DWORD nNumberOfCharsToRead, _Out_ LPDWORD
	// lpNumberOfCharsRead, _In_opt_ LPVOID pInputControl );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool ReadConsole([In] HFILE hConsoleInput, IntPtr lpBuffer, uint nNumberOfCharsToRead, out uint lpNumberOfCharsRead, in CONSOLE_READCONSOLE_CONTROL pInputControl);

	/// <summary>Reads character input from the console input buffer and removes it from the buffer.</summary>
	/// <param name="hConsoleInput">
	/// A handle to the console input buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpBuffer">
	/// <para>A pointer to a buffer that receives the data read from the console input buffer.</para>
	/// <para>
	/// The storage for this buffer is allocated from a shared heap for the process that is 64 KB in size. The maximum size of the
	/// buffer will depend on heap usage.
	/// </para>
	/// </param>
	/// <param name="nNumberOfCharsToRead">
	/// The number of characters to be read. The size of the buffer pointed to by the lpBuffer parameter should be at least bytes.
	/// </param>
	/// <param name="lpNumberOfCharsRead">A pointer to a variable that receives the number of characters actually read.</param>
	/// <param name="pInputControl">
	/// <para>
	/// A pointer to a <c>CONSOLE_READCONSOLE_CONTROL</c> structure that specifies a control character to signal the end of the read
	/// operation. This parameter can be <c>NULL</c>.
	/// </para>
	/// <para>This parameter requires Unicode input by default. For ANSI mode, set this parameter to <c>NULL</c>.</para>
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI ReadConsole( _In_ HANDLE hConsoleInput, _Out_ LPVOID lpBuffer, _In_ DWORD nNumberOfCharsToRead, _Out_ LPDWORD
	// lpNumberOfCharsRead, _In_opt_ LPVOID pInputControl );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Ansi, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool ReadConsoleA([In] HFILE hConsoleInput, IntPtr lpBuffer, uint nNumberOfCharsToRead, out uint lpNumberOfCharsRead, IntPtr pInputControl = default);

	/// <summary>Reads data from a console input buffer and removes it from the buffer.</summary>
	/// <param name="hConsoleInput">
	/// A handle to the console input buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpBuffer">
	/// <para>A pointer to an array of <c>INPUT_RECORD</c> structures that receives the input buffer data.</para>
	/// <para>
	/// The storage for this buffer is allocated from a shared heap for the process that is 64 KB in size. The maximum size of the
	/// buffer will depend on heap usage.
	/// </para>
	/// </param>
	/// <param name="nLength">The size of the array pointed to by the lpBuffer parameter, in array elements.</param>
	/// <param name="lpNumberOfEventsRead">A pointer to a variable that receives the number of input records read.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI ReadConsoleInput( _In_ HANDLE hConsoleInput, _Out_ PINPUT_RECORD lpBuffer, _In_ DWORD nLength, _Out_ LPDWORD
	// lpNumberOfEventsRead );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool ReadConsoleInput([In] HFILE hConsoleInput, [In, Out, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] INPUT_RECORD[] lpBuffer,
		uint nLength, out uint lpNumberOfEventsRead);

	/// <summary>
	/// Reads character and color attribute data from a rectangular block of character cells in a console screen buffer, and the
	/// function writes the data to a rectangular block at a specified location in the destination buffer.
	/// </summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpBuffer">
	/// <para>
	/// A pointer to a destination buffer that receives the data read from the console screen buffer. This pointer is treated as the
	/// origin of a two-dimensional array of <c>CHAR_INFO</c> structures whose size is specified by the dwBufferSize parameter.
	/// </para>
	/// <para>
	/// The storage for this buffer is allocated from a shared heap for the process that is 64 KB in size. The maximum size of the
	/// buffer will depend on heap usage.
	/// </para>
	/// </param>
	/// <param name="dwBufferSize">
	/// The size of the lpBuffer parameter, in character cells. The <c>X</c> member of the <c>COORD</c> structure is the number of
	/// columns; the <c>Y</c> member is the number of rows.
	/// </param>
	/// <param name="dwBufferCoord">
	/// The coordinates of the upper-left cell in the lpBuffer parameter that receives the data read from the console screen buffer. The
	/// <c>X</c> member of the <c>COORD</c> structure is the column, and the <c>Y</c> member is the row.
	/// </param>
	/// <param name="lpReadRegion">
	/// A pointer to a <c>SMALL_RECT</c> structure. On input, the structure members specify the upper-left and lower-right coordinates
	/// of the console screen buffer rectangle from which the function is to read. On output, the structure members specify the actual
	/// rectangle that was used.
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI ReadConsoleOutput( _In_ HANDLE hConsoleOutput, _Out_ PCHAR_INFO lpBuffer, _In_ COORD dwBufferSize, _In_ COORD
	// dwBufferCoord, _Inout_ PSMALL_RECT lpReadRegion );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool ReadConsoleOutput([In] HFILE hConsoleOutput, [In, Out, MarshalAs(UnmanagedType.LPArray)] CHAR_INFO[] lpBuffer,
		COORD dwBufferSize, COORD dwBufferCoord, ref SMALL_RECT lpReadRegion);

	/// <summary>
	/// Copies a specified number of character attributes from consecutive cells of a console screen buffer, beginning at a specified location.
	/// </summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpAttribute">
	/// <para>A pointer to a buffer that receives the attributes being used by the console screen buffer.</para>
	/// <para>
	/// The storage for this buffer is allocated from a shared heap for the process that is 64 KB in size. The maximum size of the
	/// buffer will depend on heap usage.
	/// </para>
	/// <para>For more information, see Character Attributes.</para>
	/// </param>
	/// <param name="nLength">
	/// The number of screen buffer character cells from which to read. The size of the buffer pointed to by the lpAttribute parameter
	/// should be .
	/// </param>
	/// <param name="dwReadCoord">
	/// The coordinates of the first cell in the console screen buffer from which to read, in characters. The <c>X</c> member of the
	/// <c>COORD</c> structure is the column, and the <c>Y</c> member is the row.
	/// </param>
	/// <param name="lpNumberOfAttrsRead">A pointer to a variable that receives the number of attributes actually read.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI ReadConsoleOutputAttribute( _In_ HANDLE hConsoleOutput, _Out_ LPWORD lpAttribute, _In_ DWORD nLength, _In_ COORD
	// dwReadCoord, _Out_ LPDWORD lpNumberOfAttrsRead );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool ReadConsoleOutputAttribute([In] HFILE hConsoleOutput, [In, Out, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] CHARACTER_ATTRIBUTE[] lpAttribute,
		uint nLength, COORD dwReadCoord, out uint lpNumberOfAttrsRead);

	/// <summary>Copies a number of characters from consecutive cells of a console screen buffer, beginning at a specified location.</summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpCharacter">
	/// A pointer to a buffer that receives the characters read from the console screen buffer.
	/// <para>
	/// The storage for this buffer is allocated from a shared heap for the process that is 64 KB in size.The maximum size of the buffer
	/// will depend on heap usage.
	/// </para>
	/// </param>
	/// <param name="nLength">
	/// The number of screen buffer character cells from which to read. The size of the buffer pointed to by the lpCharacter parameter
	/// should be nLength * sizeof(TCHAR).
	/// </param>
	/// <param name="dwReadCoord">
	/// The coordinates of the first cell in the console screen buffer from which to read, in characters. The X member of the COORD
	/// structure is the column, and the Y member is the row.
	/// </param>
	/// <param name="lpNumberOfCharsRead">A pointer to a variable that receives the number of characters actually read.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI ReadConsoleOutputCharacter(_In_ HANDLE hConsoleOutput, _Out_ StrPtrAuto lpCharacter, _In_ DWORD nLength, _In_ COORD
	// dwReadCoord, _Out_ LPDWORD lpNumberOfCharsRead);
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool ReadConsoleOutputCharacter([In] HFILE hConsoleOutput, [SizeDef(nameof(nLength))] StringBuilder lpCharacter, uint nLength, COORD dwReadCoord, out uint lpNumberOfCharsRead);

	/// <summary>Copies a number of characters from consecutive cells of a console screen buffer, beginning at a specified location.</summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpCharacter">
	/// A pointer to a buffer that receives the characters read from the console screen buffer.
	/// <para>
	/// The storage for this buffer is allocated from a shared heap for the process that is 64 KB in size.The maximum size of the buffer
	/// will depend on heap usage.
	/// </para>
	/// </param>
	/// <param name="nLength">
	/// The number of screen buffer character cells from which to read. The size of the buffer pointed to by the lpCharacter parameter
	/// should be nLength * sizeof(TCHAR).
	/// </param>
	/// <param name="dwReadCoord">
	/// The coordinates of the first cell in the console screen buffer from which to read, in characters. The X member of the COORD
	/// structure is the column, and the Y member is the row.
	/// </param>
	/// <param name="lpNumberOfCharsRead">A pointer to a variable that receives the number of characters actually read.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI ReadConsoleOutputCharacter(_In_ HANDLE hConsoleOutput, _Out_ StrPtrAuto lpCharacter, _In_ DWORD nLength, _In_ COORD
	// dwReadCoord, _Out_ LPDWORD lpNumberOfCharsRead);
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool ReadConsoleOutputCharacter([In] HFILE hConsoleOutput, IntPtr lpCharacter, uint nLength, COORD dwReadCoord, out uint lpNumberOfCharsRead);

	/// <summary>Resizes the internal buffers for a pseudoconsole to the given size.</summary>
	/// <param name="hPC">[in] A handle to an active psuedoconsole as opened by CreatePseudoConsole.</param>
	/// <param name="size">
	/// [in] The dimensions of the window/buffer in count of characters that will be used for the internal buffer of this pseudoconsole.
	/// </param>
	/// <returns>
	/// <para>Type: <c>HRESULT</c></para>
	/// <para>If this method succeeds, it returns <c>S_OK</c>. Otherwise, it returns an <c>HRESULT</c> error code.</para>
	/// </returns>
	/// <remarks>
	/// This function can resize the internal buffers in the pseudoconsole session to match the window/buffer size being used for
	/// display on the terminal end. This ensures that attached Command-Line Interface (CUI) applications using the Console Functions to
	/// communicate will have the correct dimensions returned in their calls.
	/// </remarks>
	// https://docs.microsoft.com/en-us/windows/console/resizepseudoconsole HRESULT WINAPI ResizePseudoConsole( _In_ HPCON hPC , _In_
	// COORD size );
	[DllImport(Lib.Kernel32, SetLastError = false, ExactSpelling = true)]
	[PInvokeData("ConsoleApi.h")]
	public static extern HRESULT ResizePseudoConsole([In] HPCON hPC, [In] COORD size);

	/// <summary>
	/// Moves a block of data in a screen buffer. The effects of the move can be limited by specifying a clipping rectangle, so the
	/// contents of the console screen buffer outside the clipping rectangle are unchanged.
	/// </summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpScrollRectangle">
	/// A pointer to a <c>SMALL_RECT</c> structure whose members specify the upper-left and lower-right coordinates of the console
	/// screen buffer rectangle to be moved.
	/// </param>
	/// <param name="lpClipRectangle">
	/// A pointer to a <c>SMALL_RECT</c> structure whose members specify the upper-left and lower-right coordinates of the console
	/// screen buffer rectangle that is affected by the scrolling. This pointer can be <c>NULL</c>.
	/// </param>
	/// <param name="dwDestinationOrigin">
	/// A <c>COORD</c> structure that specifies the upper-left corner of the new location of the lpScrollRectangle contents, in characters.
	/// </param>
	/// <param name="lpFill">
	/// A pointer to a <c>CHAR_INFO</c> structure that specifies the character and color attributes to be used in filling the cells
	/// within the intersection of lpScrollRectangle and lpClipRectangle that were left empty as a result of the move.
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI ScrollConsoleScreenBuffer( _In_ HANDLE hConsoleOutput, _In_ const SMALL_RECT *lpScrollRectangle, _In_opt_ const SMALL_RECT
	// *lpClipRectangle, _In_ COORD dwDestinationOrigin, _In_ const CHAR_INFO *lpFill );
	[DllImport(Lib.Kernel32, SetLastError = true, EntryPoint = "ScrollConsoleScreenBufferW", CharSet = CharSet.Unicode)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool ScrollConsoleScreenBuffer([In] HFILE hConsoleOutput, in SMALL_RECT lpScrollRectangle, in SMALL_RECT lpClipRectangle, COORD dwDestinationOrigin, in CHAR_INFO lpFill);

	/// <summary>
	/// Moves a block of data in a screen buffer. The effects of the move can be limited by specifying a clipping rectangle, so the
	/// contents of the console screen buffer outside the clipping rectangle are unchanged.
	/// </summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpScrollRectangle">
	/// A pointer to a <c>SMALL_RECT</c> structure whose members specify the upper-left and lower-right coordinates of the console
	/// screen buffer rectangle to be moved.
	/// </param>
	/// <param name="lpClipRectangle">
	/// A pointer to a <c>SMALL_RECT</c> structure whose members specify the upper-left and lower-right coordinates of the console
	/// screen buffer rectangle that is affected by the scrolling. This pointer can be <c>NULL</c>.
	/// </param>
	/// <param name="dwDestinationOrigin">
	/// A <c>COORD</c> structure that specifies the upper-left corner of the new location of the lpScrollRectangle contents, in characters.
	/// </param>
	/// <param name="lpFill">
	/// A pointer to a <c>CHAR_INFO</c> structure that specifies the character and color attributes to be used in filling the cells
	/// within the intersection of lpScrollRectangle and lpClipRectangle that were left empty as a result of the move.
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI ScrollConsoleScreenBuffer( _In_ HANDLE hConsoleOutput, _In_ const SMALL_RECT *lpScrollRectangle, _In_opt_ const SMALL_RECT
	// *lpClipRectangle, _In_ COORD dwDestinationOrigin, _In_ const CHAR_INFO *lpFill );
	[DllImport(Lib.Kernel32, SetLastError = true, EntryPoint = "ScrollConsoleScreenBufferW", CharSet = CharSet.Unicode)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool ScrollConsoleScreenBuffer([In] HFILE hConsoleOutput, in SMALL_RECT lpScrollRectangle, [Optional] IntPtr lpClipRectangle, COORD dwDestinationOrigin, in CHAR_INFO lpFill);

	/// <summary>Sets the specified screen buffer to be the currently displayed console screen buffer.</summary>
	/// <param name="hConsoleOutput">A handle to the console screen buffer.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI SetConsoleActiveScreenBuffer( _In_ HANDLE hConsoleOutput );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetConsoleActiveScreenBuffer([In] HFILE hConsoleOutput);

	/// <summary>
	/// Sets the input code page used by the console associated with the calling process. A console uses its input code page to
	/// translate keyboard input into the corresponding character value.
	/// </summary>
	/// <param name="wCodePageID">The identifier of the code page to be set. For more information, see Remarks.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI SetConsoleCP( _In_ UINT wCodePageID );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetConsoleCP(uint wCodePageID);

	/// <summary>
	/// <para>
	/// Adds or removes an application-defined <c>HandlerRoutine</c> function from the list of handler functions for the calling process.
	/// </para>
	/// <para>
	/// If no handler function is specified, the function sets an inheritable attribute that determines whether the calling process
	/// ignores CTRL+C signals.
	/// </para>
	/// </summary>
	/// <param name="HandlerRoutine">
	/// A pointer to the application-defined <c>HandlerRoutine</c> function to be added or removed. This parameter can be <c>NULL</c>.
	/// </param>
	/// <param name="Add">
	/// <para>If this parameter is <c>TRUE</c>, the handler is added; if it is <c>FALSE</c>, the handler is removed.</para>
	/// <para>
	/// If the HandlerRoutine parameter is <c>NULL</c>, a <c>TRUE</c> value causes the calling process to ignore CTRL+C input, and a
	/// <c>FALSE</c> value restores normal processing of CTRL+C input. This attribute of ignoring or processing CTRL+C is inherited by
	/// child processes.
	/// </para>
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI SetConsoleCtrlHandler( _In_opt_ PHANDLER_ROUTINE HandlerRoutine, _In_ BOOL Add );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetConsoleCtrlHandler(HandlerRoutine HandlerRoutine, [MarshalAs(UnmanagedType.Bool)] bool Add);

	/// <summary>Sets the size and visibility of the cursor for the specified console screen buffer.</summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpConsoleCursorInfo">
	/// A pointer to a <c>CONSOLE_CURSOR_INFO</c> structure that provides the new specifications for the console screen buffer's cursor.
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI SetConsoleCursorInfo( _In_ HANDLE hConsoleOutput, _In_ const CONSOLE_CURSOR_INFO *lpConsoleCursorInfo );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetConsoleCursorInfo([In] HFILE hConsoleOutput, in CONSOLE_CURSOR_INFO lpConsoleCursorInfo);

	/// <summary>
	/// <para>Sets the cursor position in the specified console screen buffer.</para>
	/// </summary>
	/// <param name="hConsoleOutput">
	/// <para>
	/// [in]A handle to the console screen buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </para>
	/// </param>
	/// <param name="dwCursorPosition">
	/// <para>
	/// [in]A <c>COORD</c> structure that specifies the new cursor position, in characters. The coordinates are the column and row of a
	/// screen buffer character cell. The coordinates must be within the boundaries of the console screen buffer.
	/// </para>
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	/// <remarks>
	/// <para>
	/// The cursor position determines where characters written by the <c>WriteFile</c> or <c>WriteConsole</c> function, or echoed by
	/// the <c>ReadFile</c> or <c>ReadConsole</c> function, are displayed. To determine the current position of the cursor, use the
	/// <c>GetConsoleScreenBufferInfo</c> function.
	/// </para>
	/// <para>
	/// If the new cursor position is not within the boundaries of the console screen buffer's window, the window origin changes to make
	/// the cursor visible.
	/// </para>
	/// </remarks>
	// https://docs.microsoft.com/en-us/windows/console/setconsolecursorposition BOOL WINAPI SetConsoleCursorPosition( _In_ HANDLE
	// hConsoleOutput, _In_ COORD dwCursorPosition );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "8e9abada-a64e-429f-8286-ced1169c7104")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetConsoleCursorPosition([In] HFILE hConsoleOutput, COORD dwCursorPosition);

	/// <summary>Sets the display mode of the specified console screen buffer.</summary>
	/// <param name="hConsoleOutput">A handle to the console screen buffer.</param>
	/// <param name="dwFlags">
	/// <para>The display mode of the console. This parameter can be one or more of the following values.</para>
	/// <para>
	/// <list type="table">
	/// <listheader>
	/// <term>Value</term>
	/// <term>Meaning</term>
	/// </listheader>
	/// <item>
	/// <term>CONSOLE_FULLSCREEN_MODE 1</term>
	/// <term>Text is displayed in full-screen mode.</term>
	/// </item>
	/// <item>
	/// <term>CONSOLE_WINDOWED_MODE 2</term>
	/// <term>Text is displayed in a console window.</term>
	/// </item>
	/// </list>
	/// </para>
	/// </param>
	/// <param name="lpNewScreenBufferDimensions">
	/// A pointer to a <c>COORD</c> structure that receives the new dimensions of the screen buffer, in characters.
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI SetConsoleDisplayMode( _In_ HANDLE hConsoleOutput, _In_ DWORD dwFlags, _Out_opt_ PCOORD lpNewScreenBufferDimensions );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetConsoleDisplayMode([In] HFILE hConsoleOutput, SET_CONSOLE_DISPLAY_MODE dwFlags, out COORD lpNewScreenBufferDimensions);

	/// <summary>Sets the history settings for the calling process's console.</summary>
	/// <param name="lpConsoleHistoryInfo">
	/// A pointer to a <c>CONSOLE_HISTORY_INFO</c> structure that contains the history settings for the process's console.
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI SetConsoleHistoryInfo( _In_ PCONSOLE_HISTORY_INFO lpConsoleHistoryInfo );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetConsoleHistoryInfo(in CONSOLE_HISTORY_INFO lpConsoleHistoryInfo);

	/// <summary>Sets the input mode of a console's input buffer or the output mode of a console screen buffer.</summary>
	/// <param name="hConsoleHandle">
	/// A handle to the console input buffer or a console screen buffer. The handle must have the <c>GENERIC_READ</c> access right. For
	/// more information, see Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="dwMode">
	/// <para>
	/// The input or output mode to be set. If the hConsoleHandle parameter is an input handle, the mode can be one or more of the
	/// following values. When a console is created, all input modes except <c>ENABLE_WINDOW_INPUT</c> are enabled by default.
	/// </para>
	/// <para>
	/// <list type="table">
	/// <listheader>
	/// <term>Value</term>
	/// <term>Meaning</term>
	/// </listheader>
	/// <item>
	/// <term>ENABLE_ECHO_INPUT 0x0004</term>
	/// <term>
	/// Characters read by the ReadFile or ReadConsole function are written to the active screen buffer as they are read. This mode can
	/// be used only if the ENABLE_LINE_INPUT mode is also enabled.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_EXTENDED_FLAGS 0x0080</term>
	/// <term>Required to enable or disable extended flags. See ENABLE_INSERT_MODE and ENABLE_QUICK_EDIT_MODE.</term>
	/// </item>
	/// <item>
	/// <term>ENABLE_INSERT_MODE 0x0020</term>
	/// <term>
	/// When enabled, text entered in a console window will be inserted at the current cursor location and all text following that
	/// location will not be overwritten. When disabled, all following text will be overwritten. To enable this mode, use . To disable
	/// this mode, use ENABLE_EXTENDED_FLAGS without this flag.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_LINE_INPUT 0x0002</term>
	/// <term>
	/// The ReadFile or ReadConsole function returns only when a carriage return character is read. If this mode is disabled, the
	/// functions return when one or more characters are available.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_MOUSE_INPUT 0x0010</term>
	/// <term>
	/// If the mouse pointer is within the borders of the console window and the window has the keyboard focus, mouse events generated
	/// by mouse movement and button presses are placed in the input buffer. These events are discarded by ReadFile or ReadConsole, even
	/// when this mode is enabled.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_PROCESSED_INPUT 0x0001</term>
	/// <term>
	/// CTRL+C is processed by the system and is not placed in the input buffer. If the input buffer is being read by ReadFile or
	/// ReadConsole, other control keys are processed by the system and are not returned in the ReadFile or ReadConsole buffer. If the
	/// ENABLE_LINE_INPUT mode is also enabled, backspace, carriage return, and line feed characters are handled by the system.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_QUICK_EDIT_MODE 0x0040</term>
	/// <term>
	/// This flag enables the user to use the mouse to select and edit text. To enable this mode, use . To disable this mode, use
	/// ENABLE_EXTENDED_FLAGS without this flag.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_WINDOW_INPUT 0x0008</term>
	/// <term>
	/// User interactions that change the size of the console screen buffer are reported in the console's input buffer. Information
	/// about these events can be read from the input buffer by applications using the ReadConsoleInput function, but not by those using
	/// ReadFile or ReadConsole.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_VIRTUAL_TERMINAL_INPUT 0x0200</term>
	/// <term>
	/// Setting this flag directs the Virtual Terminal processing engine to convert user input received by the console window into
	/// Console Virtual Terminal Sequences that can be retrieved by a supporting application through ReadFile or ReadConsole functions.
	/// The typical usage of this flag is intended in conjunction with ENABLE_VIRTUAL_TERMINAL_PROCESSING on the output handle to
	/// connect to an application that communicates exclusively via virtual terminal sequences.
	/// </term>
	/// </item>
	/// </list>
	/// </para>
	/// <para>
	/// If the hConsoleHandle parameter is a screen buffer handle, the mode can be one or more of the following values. When a screen
	/// buffer is created, both output modes are enabled by default.
	/// </para>
	/// <para>
	/// <list type="table">
	/// <listheader>
	/// <term>Value</term>
	/// <term>Meaning</term>
	/// </listheader>
	/// <item>
	/// <term>ENABLE_PROCESSED_OUTPUT 0x0001</term>
	/// <term>
	/// Characters written by the WriteFile or WriteConsole function or echoed by the ReadFile or ReadConsole function are examined for
	/// ASCII control sequences and the correct action is performed. Backspace, tab, bell, carriage return, and line feed characters are processed.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_WRAP_AT_EOL_OUTPUT 0x0002</term>
	/// <term>
	/// When writing with WriteFile or WriteConsole or echoing with ReadFile or ReadConsole, the cursor moves to the beginning of the
	/// next row when it reaches the end of the current row. This causes the rows displayed in the console window to scroll up
	/// automatically when the cursor advances beyond the last row in the window. It also causes the contents of the console screen
	/// buffer to scroll up (discarding the top row of the console screen
	/// buffer) when the cursor advances beyond the last row in the console screen buffer. If this mode is disabled, the last character
	/// in the row is overwritten with any subsequent characters.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_VIRTUAL_TERMINAL_PROCESSING 0x0004</term>
	/// <term>
	/// When writing with WriteFile or WriteConsole, characters are parsed for VT100 and similar control character sequences that
	/// control cursor movement, color/font mode, and other operations that can also be performed via the existing Console APIs. For
	/// more information, see Console Virtual Terminal Sequences.
	/// </term>
	/// </item>
	/// <item>
	/// <term>DISABLE_NEWLINE_AUTO_RETURN 0x0008</term>
	/// <term>
	/// When writing with WriteFile or WriteConsole, this adds an additional state to end-of-line wrapping that can delay the cursor
	/// move and buffer scroll operations. Normally when ENABLE_WRAP_AT_EOL_OUTPUT is set and text reaches the end of the line, the
	/// cursor will immediately move to the next line and the contents of the buffer will scroll up by one line. In contrast with this
	/// flag set, the scroll operation and cursor move is delayed until the next character arrives. The written character will be
	/// printed in the final position on the line and the cursor will remain above this character as if ENABLE_WRAP_AT_EOL_OUTPUT was
	/// off, but the next printable character will be printed as if ENABLE_WRAP_AT_EOL_OUTPUT is on. No overwrite will occur.
	/// Specifically, the cursor quickly advances down to the following line, a scroll is performed if necessary, the character is
	/// printed, and the cursor advances one more position. The typical usage of this flag is intended in conjunction with setting
	/// ENABLE_VIRTUAL_TERMINAL_PROCESSING to better emulate a terminal emulator where writing the final character on the screen (in the
	/// bottom right corner) without triggering an immediate scroll is the desired behavior.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_LVB_GRID_WORLDWIDE 0x0010</term>
	/// <term>
	/// The APIs for writing character attributes including WriteConsoleOutput and WriteConsoleOutputAttribute allow the usage of flags
	/// from character attributes to adjust the color of the foreground and background of text. Additionally, a range of DBCS flags was
	/// specified with the COMMON_LVB prefix. Historically, these flags only functioned in DBCS code pages for Chinese, Japanese, and
	/// Korean languages. With exception of the leading byte and trailing byte flags, the remaining flags describing line drawing and
	/// reverse video (swap foreground and background colors) can be useful for other languages to emphasize portions of output. With
	/// exception of the leading byte and trailing byte flags, the remaining flags describing line drawing and reverse video (swap
	/// foreground and background colors) can be useful for other languages to emphasize portions of output. Setting this console mode
	/// flag will allow these attributes to be used in every code page on every language. It is off by default to maintain compatibility
	/// with known applications that have historically taken advantage of the console ignoring these flags on non-CJK machines to store
	/// bits in these fields for their own purposes or by accident. Note that using the ENABLE_VIRTUAL_TERMINAL_PROCESSING mode can
	/// result in LVB grid and reverse video flags being set while this flag is still off if the attached application requests
	/// underlining or inverse video via Console Virtual Terminal Sequences.
	/// </term>
	/// </item>
	/// </list>
	/// </para>
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI SetConsoleMode( _In_ HANDLE hConsoleHandle, _In_ DWORD dwMode );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetConsoleMode([In] HFILE hConsoleHandle, CONSOLE_INPUT_MODE dwMode);

	/// <summary>Sets the input mode of a console's input buffer or the output mode of a console screen buffer.</summary>
	/// <param name="hConsoleHandle">
	/// A handle to the console input buffer or a console screen buffer. The handle must have the <c>GENERIC_READ</c> access right. For
	/// more information, see Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="dwMode">
	/// <para>
	/// The input or output mode to be set. If the hConsoleHandle parameter is an input handle, the mode can be one or more of the
	/// following values. When a console is created, all input modes except <c>ENABLE_WINDOW_INPUT</c> are enabled by default.
	/// </para>
	/// <para>
	/// <list type="table">
	/// <listheader>
	/// <term>Value</term>
	/// <term>Meaning</term>
	/// </listheader>
	/// <item>
	/// <term>ENABLE_ECHO_INPUT 0x0004</term>
	/// <term>
	/// Characters read by the ReadFile or ReadConsole function are written to the active screen buffer as they are read. This mode can
	/// be used only if the ENABLE_LINE_INPUT mode is also enabled.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_EXTENDED_FLAGS 0x0080</term>
	/// <term>Required to enable or disable extended flags. See ENABLE_INSERT_MODE and ENABLE_QUICK_EDIT_MODE.</term>
	/// </item>
	/// <item>
	/// <term>ENABLE_INSERT_MODE 0x0020</term>
	/// <term>
	/// When enabled, text entered in a console window will be inserted at the current cursor location and all text following that
	/// location will not be overwritten. When disabled, all following text will be overwritten. To enable this mode, use . To disable
	/// this mode, use ENABLE_EXTENDED_FLAGS without this flag.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_LINE_INPUT 0x0002</term>
	/// <term>
	/// The ReadFile or ReadConsole function returns only when a carriage return character is read. If this mode is disabled, the
	/// functions return when one or more characters are available.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_MOUSE_INPUT 0x0010</term>
	/// <term>
	/// If the mouse pointer is within the borders of the console window and the window has the keyboard focus, mouse events generated
	/// by mouse movement and button presses are placed in the input buffer. These events are discarded by ReadFile or ReadConsole, even
	/// when this mode is enabled.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_PROCESSED_INPUT 0x0001</term>
	/// <term>
	/// CTRL+C is processed by the system and is not placed in the input buffer. If the input buffer is being read by ReadFile or
	/// ReadConsole, other control keys are processed by the system and are not returned in the ReadFile or ReadConsole buffer. If the
	/// ENABLE_LINE_INPUT mode is also enabled, backspace, carriage return, and line feed characters are handled by the system.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_QUICK_EDIT_MODE 0x0040</term>
	/// <term>
	/// This flag enables the user to use the mouse to select and edit text. To enable this mode, use . To disable this mode, use
	/// ENABLE_EXTENDED_FLAGS without this flag.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_WINDOW_INPUT 0x0008</term>
	/// <term>
	/// User interactions that change the size of the console screen buffer are reported in the console's input buffer. Information
	/// about these events can be read from the input buffer by applications using the ReadConsoleInput function, but not by those using
	/// ReadFile or ReadConsole.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_VIRTUAL_TERMINAL_INPUT 0x0200</term>
	/// <term>
	/// Setting this flag directs the Virtual Terminal processing engine to convert user input received by the console window into
	/// Console Virtual Terminal Sequences that can be retrieved by a supporting application through ReadFile or ReadConsole functions.
	/// The typical usage of this flag is intended in conjunction with ENABLE_VIRTUAL_TERMINAL_PROCESSING on the output handle to
	/// connect to an application that communicates exclusively via virtual terminal sequences.
	/// </term>
	/// </item>
	/// </list>
	/// </para>
	/// <para>
	/// If the hConsoleHandle parameter is a screen buffer handle, the mode can be one or more of the following values. When a screen
	/// buffer is created, both output modes are enabled by default.
	/// </para>
	/// <para>
	/// <list type="table">
	/// <listheader>
	/// <term>Value</term>
	/// <term>Meaning</term>
	/// </listheader>
	/// <item>
	/// <term>ENABLE_PROCESSED_OUTPUT 0x0001</term>
	/// <term>
	/// Characters written by the WriteFile or WriteConsole function or echoed by the ReadFile or ReadConsole function are examined for
	/// ASCII control sequences and the correct action is performed. Backspace, tab, bell, carriage return, and line feed characters are processed.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_WRAP_AT_EOL_OUTPUT 0x0002</term>
	/// <term>
	/// When writing with WriteFile or WriteConsole or echoing with ReadFile or ReadConsole, the cursor moves to the beginning of the
	/// next row when it reaches the end of the current row. This causes the rows displayed in the console window to scroll up
	/// automatically when the cursor advances beyond the last row in the window. It also causes the contents of the console screen
	/// buffer to scroll up (discarding the top row of the console screen
	/// buffer) when the cursor advances beyond the last row in the console screen buffer. If this mode is disabled, the last character
	/// in the row is overwritten with any subsequent characters.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_VIRTUAL_TERMINAL_PROCESSING 0x0004</term>
	/// <term>
	/// When writing with WriteFile or WriteConsole, characters are parsed for VT100 and similar control character sequences that
	/// control cursor movement, color/font mode, and other operations that can also be performed via the existing Console APIs. For
	/// more information, see Console Virtual Terminal Sequences.
	/// </term>
	/// </item>
	/// <item>
	/// <term>DISABLE_NEWLINE_AUTO_RETURN 0x0008</term>
	/// <term>
	/// When writing with WriteFile or WriteConsole, this adds an additional state to end-of-line wrapping that can delay the cursor
	/// move and buffer scroll operations. Normally when ENABLE_WRAP_AT_EOL_OUTPUT is set and text reaches the end of the line, the
	/// cursor will immediately move to the next line and the contents of the buffer will scroll up by one line. In contrast with this
	/// flag set, the scroll operation and cursor move is delayed until the next character arrives. The written character will be
	/// printed in the final position on the line and the cursor will remain above this character as if ENABLE_WRAP_AT_EOL_OUTPUT was
	/// off, but the next printable character will be printed as if ENABLE_WRAP_AT_EOL_OUTPUT is on. No overwrite will occur.
	/// Specifically, the cursor quickly advances down to the following line, a scroll is performed if necessary, the character is
	/// printed, and the cursor advances one more position. The typical usage of this flag is intended in conjunction with setting
	/// ENABLE_VIRTUAL_TERMINAL_PROCESSING to better emulate a terminal emulator where writing the final character on the screen (in the
	/// bottom right corner) without triggering an immediate scroll is the desired behavior.
	/// </term>
	/// </item>
	/// <item>
	/// <term>ENABLE_LVB_GRID_WORLDWIDE 0x0010</term>
	/// <term>
	/// The APIs for writing character attributes including WriteConsoleOutput and WriteConsoleOutputAttribute allow the usage of flags
	/// from character attributes to adjust the color of the foreground and background of text. Additionally, a range of DBCS flags was
	/// specified with the COMMON_LVB prefix. Historically, these flags only functioned in DBCS code pages for Chinese, Japanese, and
	/// Korean languages. With exception of the leading byte and trailing byte flags, the remaining flags describing line drawing and
	/// reverse video (swap foreground and background colors) can be useful for other languages to emphasize portions of output. With
	/// exception of the leading byte and trailing byte flags, the remaining flags describing line drawing and reverse video (swap
	/// foreground and background colors) can be useful for other languages to emphasize portions of output. Setting this console mode
	/// flag will allow these attributes to be used in every code page on every language. It is off by default to maintain compatibility
	/// with known applications that have historically taken advantage of the console ignoring these flags on non-CJK machines to store
	/// bits in these fields for their own purposes or by accident. Note that using the ENABLE_VIRTUAL_TERMINAL_PROCESSING mode can
	/// result in LVB grid and reverse video flags being set while this flag is still off if the attached application requests
	/// underlining or inverse video via Console Virtual Terminal Sequences.
	/// </term>
	/// </item>
	/// </list>
	/// </para>
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI SetConsoleMode( _In_ HANDLE hConsoleHandle, _In_ DWORD dwMode );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetConsoleMode([In] HFILE hConsoleHandle, CONSOLE_OUTPUT_MODE dwMode);

	/// <summary>
	/// Sets the output code page used by the console associated with the calling process. A console uses its output code page to
	/// translate the character values written by the various output functions into the images displayed in the console window.
	/// </summary>
	/// <param name="wCodePageID">The identifier of the code page to set. For more information, see Remarks.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI SetConsoleOutputCP( _In_ UINT wCodePageID );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetConsoleOutputCP(uint wCodePageID);

	/// <summary>Sets extended information about the specified console screen buffer.</summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_WRITE</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpConsoleScreenBufferInfoEx">
	/// A <c>CONSOLE_SCREEN_BUFFER_INFOEX</c> structure that contains the console screen buffer information.
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI SetConsoleScreenBufferInfoEx( _In_ HANDLE hConsoleOutput, _In_ PCONSOLE_SCREEN_BUFFER_INFOEX
	// lpConsoleScreenBufferInfoEx );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	public static extern bool SetConsoleScreenBufferInfoEx([In] HFILE hConsoleOutput, in CONSOLE_SCREEN_BUFFER_INFOEX lpConsoleScreenBufferInfoEx);

	/// <summary>Changes the size of the specified console screen buffer.</summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="dwSize">
	/// A <c>COORD</c> structure that specifies the new size of the console screen buffer, in character rows and columns. The specified
	/// width and height cannot be less than the width and height of the console screen buffer's window. The specified dimensions also
	/// cannot be less than the minimum size allowed by the system. This minimum depends on the current font size for the console
	/// (selected by the user) and the <c>SM_CXMIN</c> and <c>SM_CYMIN</c> values returned by the <c>GetSystemMetrics</c> function.
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI SetConsoleScreenBufferSize( _In_ HANDLE hConsoleOutput, _In_ COORD dwSize );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetConsoleScreenBufferSize([In] HFILE hConsoleOutput, COORD dwSize);

	/// <summary>
	/// Sets the attributes of characters written to the console screen buffer by the <c>WriteFile</c> or <c>WriteConsole</c> function,
	/// or echoed by the <c>ReadFile</c> or <c>ReadConsole</c> function. This function affects text written after the function call.
	/// </summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="wAttributes">The character attributes.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI SetConsoleTextAttribute( _In_ HANDLE hConsoleOutput, _In_ WORD wAttributes );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetConsoleTextAttribute([In] HFILE hConsoleOutput, CHARACTER_ATTRIBUTE wAttributes);

	/// <summary>Sets the title for the current console window.</summary>
	/// <param name="lpConsoleTitle">
	/// The string to be displayed in the title bar of the console window. The total size must be less than 64K.
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI SetConsoleTitle( _In_ LPCTSTR lpConsoleTitle );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetConsoleTitle(string lpConsoleTitle);

	/// <summary>Sets the current size and position of a console screen buffer's window.</summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_READ</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="bAbsolute">
	/// If this parameter is <c>TRUE</c>, the coordinates specify the new upper-left and lower-right corners of the window. If it is
	/// <c>FALSE</c>, the coordinates are relative to the current window-corner coordinates.
	/// </param>
	/// <param name="lpConsoleWindow">
	/// A pointer to a <c>SMALL_RECT</c> structure that specifies the new upper-left and lower-right corners of the window.
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI SetConsoleWindowInfo( _In_ HANDLE hConsoleOutput, _In_ BOOL bAbsolute, _In_ const SMALL_RECT *lpConsoleWindow );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetConsoleWindowInfo([In] HFILE hConsoleOutput, [MarshalAs(UnmanagedType.Bool)] bool bAbsolute, in SMALL_RECT lpConsoleWindow);

	/// <summary>Sets extended information about the current console font.</summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_WRITE</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="bMaximumWindow">
	/// If this parameter is <c>TRUE</c>, font information is set for the maximum window size. If this parameter is <c>FALSE</c>, font
	/// information is set for the current window size.
	/// </param>
	/// <param name="lpConsoleCurrentFontEx">A pointer to a <c>CONSOLE_FONT_INFOEX</c> structure that contains the font information.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI SetCurrentConsoleFontEx( _In_ HANDLE hConsoleOutput, _In_ BOOL bMaximumWindow, _In_ PCONSOLE_FONT_INFOEX
	// lpConsoleCurrentFontEx );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	public static extern bool SetCurrentConsoleFontEx([In] HFILE hConsoleOutput, [MarshalAs(UnmanagedType.Bool)] bool bMaximumWindow, in CONSOLE_FONT_INFOEX lpConsoleCurrentFontEx);

	/// <summary>Converts a <see cref="ConsoleColor"/> to the color value within a <see cref="CHARACTER_ATTRIBUTE"/> enum.</summary>
	/// <param name="cc">The <c>ConsoleColor</c> value.</param>
	/// <param name="backGround">
	/// if set to <c>true</c>, the conversion represents a background color; otherwise it is a foreground color.
	/// </param>
	/// <returns>The equivalent <c>CHARACTER_ATTRIBUTE</c> value.</returns>
	public static CHARACTER_ATTRIBUTE ToCharAttr(this ConsoleColor cc, bool backGround = false) => backGround ? (CHARACTER_ATTRIBUTE)((ushort)cc << 4) : (CHARACTER_ATTRIBUTE)cc;

	/// <summary>Writes a character string to a console screen buffer beginning at the current cursor location.</summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_WRITE</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpBuffer">
	/// <para>A pointer to a buffer that contains characters to be written to the console screen buffer.</para>
	/// <para>
	/// The storage for this buffer is allocated from a shared heap for the process that is 64 KB in size. The maximum size of the
	/// buffer will depend on heap usage.
	/// </para>
	/// </param>
	/// <param name="nNumberOfCharsToWrite">
	/// The number of characters to be written. If the total size of the specified number of characters exceeds the available heap, the
	/// function fails with <c>ERROR_NOT_ENOUGH_MEMORY</c>.
	/// </param>
	/// <param name="lpNumberOfCharsWritten">A pointer to a variable that receives the number of characters actually written.</param>
	/// <param name="lpReserved">Reserved; must be <c>NULL</c>.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI WriteConsole( _In_ HANDLE hConsoleOutput, _In_ const VOID *lpBuffer, _In_ DWORD nNumberOfCharsToWrite, _Out_ LPDWORD
	// lpNumberOfCharsWritten, _Reserved_ LPVOID lpReserved );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool WriteConsole([In] HFILE hConsoleOutput, [In] char[] lpBuffer, uint nNumberOfCharsToWrite, out uint lpNumberOfCharsWritten, IntPtr lpReserved = default);

	/// <summary>Writes a character string to a console screen buffer beginning at the current cursor location.</summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_WRITE</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpBuffer">
	/// <para>A pointer to a buffer that contains characters to be written to the console screen buffer.</para>
	/// <para>
	/// The storage for this buffer is allocated from a shared heap for the process that is 64 KB in size. The maximum size of the
	/// buffer will depend on heap usage.
	/// </para>
	/// </param>
	/// <param name="nNumberOfCharsToWrite">
	/// The number of characters to be written. If the total size of the specified number of characters exceeds the available heap, the
	/// function fails with <c>ERROR_NOT_ENOUGH_MEMORY</c>.
	/// </param>
	/// <param name="lpNumberOfCharsWritten">A pointer to a variable that receives the number of characters actually written.</param>
	/// <param name="lpReserved">Reserved; must be <c>NULL</c>.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI WriteConsole( _In_ HANDLE hConsoleOutput, _In_ const VOID *lpBuffer, _In_ DWORD nNumberOfCharsToWrite, _Out_ LPDWORD
	// lpNumberOfCharsWritten, _Reserved_ LPVOID lpReserved );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool WriteConsole([In] HFILE hConsoleOutput, string lpBuffer, uint nNumberOfCharsToWrite, out uint lpNumberOfCharsWritten, IntPtr lpReserved = default);

	/// <summary>Writes a character string to a console screen buffer beginning at the current cursor location.</summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_WRITE</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpBuffer">
	/// <para>A pointer to a buffer that contains characters to be written to the console screen buffer.</para>
	/// <para>
	/// The storage for this buffer is allocated from a shared heap for the process that is 64 KB in size. The maximum size of the
	/// buffer will depend on heap usage.
	/// </para>
	/// </param>
	/// <param name="nNumberOfCharsToWrite">
	/// The number of characters to be written. If the total size of the specified number of characters exceeds the available heap, the
	/// function fails with <c>ERROR_NOT_ENOUGH_MEMORY</c>.
	/// </param>
	/// <param name="lpNumberOfCharsWritten">A pointer to a variable that receives the number of characters actually written.</param>
	/// <param name="lpReserved">Reserved; must be <c>NULL</c>.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI WriteConsole( _In_ HANDLE hConsoleOutput, _In_ const VOID *lpBuffer, _In_ DWORD nNumberOfCharsToWrite, _Out_ LPDWORD
	// lpNumberOfCharsWritten, _Reserved_ LPVOID lpReserved );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Ansi, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool WriteConsoleA([In] HFILE hConsoleOutput, string lpBuffer, uint nNumberOfCharsToWrite, out uint lpNumberOfCharsWritten, IntPtr lpReserved = default);

	/// <summary>Writes data directly to the console input buffer.</summary>
	/// <param name="hConsoleInput">
	/// A handle to the console input buffer. The handle must have the <c>GENERIC_WRITE</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpBuffer">
	/// <para>A pointer to an array of <c>INPUT_RECORD</c> structures that contain data to be written to the input buffer.</para>
	/// <para>
	/// The storage for this buffer is allocated from a shared heap for the process that is 64 KB in size. The maximum size of the
	/// buffer will depend on heap usage.
	/// </para>
	/// </param>
	/// <param name="nLength">The number of input records to be written.</param>
	/// <param name="lpNumberOfEventsWritten">A pointer to a variable that receives the number of input records actually written.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI WriteConsoleInput( _In_ HANDLE hConsoleInput, _In_ const INPUT_RECORD *lpBuffer, _In_ DWORD nLength, _Out_ LPDWORD
	// lpNumberOfEventsWritten );
	[DllImport(Lib.Kernel32, SetLastError = true, EntryPoint = "WriteConsoleInputW", CharSet = CharSet.Unicode)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool WriteConsoleInput([In] HFILE hConsoleInput, [In] INPUT_RECORD[] lpBuffer, uint nLength, out uint lpNumberOfEventsWritten);

	/// <summary>
	/// Writes character and color attribute data to a specified rectangular block of character cells in a console screen buffer. The
	/// data to be written is taken from a correspondingly sized rectangular block at a specified location in the source buffer.
	/// </summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_WRITE</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpBuffer">
	/// <para>
	/// The data to be written to the console screen buffer. This pointer is treated as the origin of a two-dimensional array of
	/// <c>CHAR_INFO</c> structures whose size is specified by the dwBufferSize parameter.
	/// </para>
	/// <para>
	/// The storage for this buffer is allocated from a shared heap for the process that is 64 KB in size. The maximum size of the
	/// buffer will depend on heap usage.
	/// </para>
	/// </param>
	/// <param name="dwBufferSize">
	/// The size of the buffer pointed to by the lpBuffer parameter, in character cells. The <c>X</c> member of the <c>COORD</c>
	/// structure is the number of columns; the <c>Y</c> member is the number of rows.
	/// </param>
	/// <param name="dwBufferCoord">
	/// The coordinates of the upper-left cell in the buffer pointed to by the lpBuffer parameter. The <c>X</c> member of the
	/// <c>COORD</c> structure is the column, and the <c>Y</c> member is the row.
	/// </param>
	/// <param name="lpWriteRegion">
	/// A pointer to a <c>SMALL_RECT</c> structure. On input, the structure members specify the upper-left and lower-right coordinates
	/// of the console screen buffer rectangle to write to. On output, the structure members specify the actual rectangle that was used.
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI WriteConsoleOutput( _In_ HANDLE hConsoleOutput, _In_ const CHAR_INFO *lpBuffer, _In_ COORD dwBufferSize, _In_ COORD
	// dwBufferCoord, _Inout_ PSMALL_RECT lpWriteRegion );
	[DllImport(Lib.Kernel32, SetLastError = true, EntryPoint = "WriteConsoleOutputW", CharSet = CharSet.Unicode)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool WriteConsoleOutput([In] HFILE hConsoleOutput, [In] CHAR_INFO[] lpBuffer, COORD dwBufferSize, COORD dwBufferCoord, ref SMALL_RECT lpWriteRegion);

	/// <summary>
	/// Copies a number of character attributes to consecutive cells of a console screen buffer, beginning at a specified location.
	/// </summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_WRITE</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpAttribute">
	/// The attributes to be used when writing to the console screen buffer. For more information, see Character Attributes.
	/// </param>
	/// <param name="nLength">
	/// <para>The number of screen buffer character cells to which the attributes will be copied.</para>
	/// <para>
	/// The storage for this buffer is allocated from a shared heap for the process that is 64 KB in size. The maximum size of the
	/// buffer will depend on heap usage.
	/// </para>
	/// </param>
	/// <param name="dwWriteCoord">
	/// A <c>COORD</c> structure that specifies the character coordinates of the first cell in the console screen buffer to which the
	/// attributes will be written.
	/// </param>
	/// <param name="lpNumberOfAttrsWritten">
	/// A pointer to a variable that receives the number of attributes actually written to the console screen buffer.
	/// </param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI WriteConsoleOutputAttribute( _In_ HANDLE hConsoleOutput, _In_ const WORD *lpAttribute, _In_ DWORD nLength, _In_ COORD
	// dwWriteCoord, _Out_ LPDWORD lpNumberOfAttrsWritten );
	[DllImport(Lib.Kernel32, SetLastError = true, ExactSpelling = true)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool WriteConsoleOutputAttribute([In] HFILE hConsoleOutput, [In, Out, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] CHARACTER_ATTRIBUTE[] lpAttribute,
		uint nLength, COORD dwWriteCoord, out uint lpNumberOfAttrsWritten);

	/// <summary>Copies a number of characters to consecutive cells of a console screen buffer, beginning at a specified location.</summary>
	/// <param name="hConsoleOutput">
	/// A handle to the console screen buffer. The handle must have the <c>GENERIC_WRITE</c> access right. For more information, see
	/// Console Buffer Security and Access Rights.
	/// </param>
	/// <param name="lpCharacter">
	/// <para>The characters to be written to the console screen buffer.</para>
	/// <para>
	/// The storage for this buffer is allocated from a shared heap for the process that is 64 KB in size. The maximum size of the
	/// buffer will depend on heap usage.
	/// </para>
	/// </param>
	/// <param name="nLength">The number of characters to be written.</param>
	/// <param name="dwWriteCoord">
	/// A <c>COORD</c> structure that specifies the character coordinates of the first cell in the console screen buffer to which
	/// characters will be written.
	/// </param>
	/// <param name="lpNumberOfCharsWritten">A pointer to a variable that receives the number of characters actually written.</param>
	/// <returns>
	/// <para>If the function succeeds, the return value is nonzero.</para>
	/// <para>If the function fails, the return value is zero. To get extended error information, call <c>GetLastError</c>.</para>
	/// </returns>
	// BOOL WINAPI WriteConsoleOutputCharacter( _In_ HANDLE hConsoleOutput, _In_ LPCTSTR lpCharacter, _In_ DWORD nLength, _In_ COORD
	// dwWriteCoord, _Out_ LPDWORD lpNumberOfCharsWritten );
	[DllImport(Lib.Kernel32, SetLastError = true, CharSet = CharSet.Auto)]
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool WriteConsoleOutputCharacter([In] HFILE hConsoleOutput, string lpCharacter, uint nLength, COORD dwWriteCoord, out uint lpNumberOfCharsWritten);

	/// <summary>Controls how <b>AllocConsoleWithOptions</b> allocates a console window.</summary>
	// https://learn.microsoft.com/en-us/windows/console/alloc-console-options
	// typedef struct _ALLOC_CONSOLE_OPTIONS { ALLOC_CONSOLE_MODE mode; BOOL useShowWindow; WORD showWindow; } ALLOC_CONSOLE_OPTIONS, *PALLOC_CONSOLE_OPTIONS;
	[PInvokeData("ConsoleApi.h")]
	[StructLayout(LayoutKind.Sequential)]
	public struct ALLOC_CONSOLE_OPTIONS
	{
		/// <summary>
		///   <para>This parameter can be one of the following values:</para>
		///   <list type="table">
		///     <listheader>
		///       <description>Value</description>
		///       <description>Meaning</description>
		///     </listheader>
		///     <item>
		///       <description>
		///         <b>ALLOC_CONSOLE_MODE_DEFAULT</b> 0</description>
		///       <description>Allocate a console session if one was requested by the parent process.</description>
		///     </item>
		///     <item>
		///       <description>
		///         <b>ALLOC_CONSOLE_MODE_NEW_WINDOW</b> 1</description>
		///       <description>Allocate a console session with a window, even if this process was created with <b>CREATE_NO_CONSOLE</b> or <b>DETACHED_PROCESS</b>.</description>
		///     </item>
		///     <item>
		///       <description>
		///         <b>ALLOC_CONSOLE_MODE_NO_WINDOW</b> 2</description>
		///       <description>Allocate a console session without a window, even if this process was created with <b>CREATE_NEW_WINDOW</b> or <b>DETACHED_PROCESS</b>.</description>
		///     </item>
		///   </list>
		/// </summary>
		public ALLOC_CONSOLE_MODE mode;

		/// <summary>Specifies whether the <b>showWindow</b> parameter should be used.</summary>
		[MarshalAs(UnmanagedType.Bool)]
		public bool useShowWindow;

		private short _showWindow;

		/// <summary>
		/// If <b>useShowWindow</b> is <b>TRUE</b>, this specifies the <b>nCmdShow</b> used to show the console window. See
		/// <c><b>ShowWindow</b></c> for more information.
		/// </summary>
		public ShowWindowCommand showWindow { get => (ShowWindowCommand)_showWindow; set => _showWindow = unchecked((short)value); }
	}
	/// <summary>
	/// Specifies a Unicode or ANSI character and its attributes. This structure is used by console functions to read from and write to
	/// a console screen buffer.
	/// </summary>
	/// <remarks>Initializes a new instance of the <see cref="CHAR_INFO"/> struct.</remarks>
	/// <param name="char">A Unicode character.</param>
	/// <param name="attr">The character attributes.</param>
	// typedef struct _CHAR_INFO { union { WCHAR UnicodeChar; CHAR AsciiChar; } Char; WORD Attributes; } CHAR_INFO, *PCHAR_INFO;
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[StructLayout(LayoutKind.Sequential, Pack = 2, CharSet = CharSet.Unicode)]
	public struct CHAR_INFO(char @char, CHARACTER_ATTRIBUTE attr = 0)
	{
		/// <summary>Translated Unicode character.</summary>
		public char Char = @char;

		/// <summary>
		/// <para>The character attributes. This member can be zero or any combination of the following values.</para>
		/// <para>
		/// <list type="table">
		/// <listheader>
		/// <term>Value</term>
		/// <term>Meaning</term>
		/// </listheader>
		/// <item>
		/// <term>FOREGROUND_BLUE 0x0001</term>
		/// <term>Text color contains blue.</term>
		/// </item>
		/// <item>
		/// <term>FOREGROUND_GREEN 0x0002</term>
		/// <term>Text color contains green.</term>
		/// </item>
		/// <item>
		/// <term>FOREGROUND_RED 0x0004</term>
		/// <term>Text color contains red.</term>
		/// </item>
		/// <item>
		/// <term>FOREGROUND_INTENSITY 0x0008</term>
		/// <term>Text color is intensified.</term>
		/// </item>
		/// <item>
		/// <term>BACKGROUND_BLUE 0x0010</term>
		/// <term>Background color contains blue.</term>
		/// </item>
		/// <item>
		/// <term>BACKGROUND_GREEN 0x0020</term>
		/// <term>Background color contains green.</term>
		/// </item>
		/// <item>
		/// <term>BACKGROUND_RED 0x0040</term>
		/// <term>Background color contains red.</term>
		/// </item>
		/// <item>
		/// <term>BACKGROUND_INTENSITY 0x0080</term>
		/// <term>Background color is intensified.</term>
		/// </item>
		/// <item>
		/// <term>COMMON_LVB_LEADING_BYTE 0x0100</term>
		/// <term>Leading byte.</term>
		/// </item>
		/// <item>
		/// <term>COMMON_LVB_TRAILING_BYTE 0x0200</term>
		/// <term>Trailing byte.</term>
		/// </item>
		/// <item>
		/// <term>COMMON_LVB_GRID_HORIZONTAL 0x0400</term>
		/// <term>Top horizontal</term>
		/// </item>
		/// <item>
		/// <term>COMMON_LVB_GRID_LVERTICAL 0x0800</term>
		/// <term>Left vertical.</term>
		/// </item>
		/// <item>
		/// <term>COMMON_LVB_GRID_RVERTICAL 0x1000</term>
		/// <term>Right vertical.</term>
		/// </item>
		/// <item>
		/// <term>COMMON_LVB_REVERSE_VIDEO 0x4000</term>
		/// <term>Reverse foreground and background attribute.</term>
		/// </item>
		/// <item>
		/// <term>COMMON_LVB_UNDERSCORE 0x8000</term>
		/// <term>Underscore.</term>
		/// </item>
		/// </list>
		/// </para>
		/// </summary>
		public CHARACTER_ATTRIBUTE Attributes = attr;
	}

	/// <summary>Contains information about the console cursor.</summary>
	// typedef struct _CONSOLE_CURSOR_INFO { DWORD dwSize; BOOL bVisible; } CONSOLE_CURSOR_INFO, *PCONSOLE_CURSOR_INFO;
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[StructLayout(LayoutKind.Sequential)]
	public struct CONSOLE_CURSOR_INFO
	{
		/// <summary>
		/// The percentage of the character cell that is filled by the cursor. This value is between 1 and 100. The cursor appearance
		/// varies, ranging from completely filling the cell to showing up as a horizontal line at the bottom of the cell.
		/// </summary>
		public uint dwSize;

		/// <summary>The visibility of the cursor. If the cursor is visible, this member is <c>TRUE</c>.</summary>
		[MarshalAs(UnmanagedType.Bool)]
		public bool bVisible;
	}

	/// <summary>Contains information for a console font.</summary>
	// typedef struct _CONSOLE_FONT_INFO { DWORD nFont; COORD dwFontSize; } CONSOLE_FONT_INFO, *PCONSOLE_FONT_INFO;
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[StructLayout(LayoutKind.Sequential)]
	public struct CONSOLE_FONT_INFO
	{
		/// <summary>The index of the font in the system's console font table.</summary>
		public uint nFont;

		/// <summary>
		/// A <c>COORD</c> structure that contains the width and height of each character in the font, in logical units. The <c>X</c>
		/// member contains the width, while the <c>Y</c> member contains the height.
		/// </summary>
		public COORD dwFontSize;
	}

	/// <summary>Contains extended information for a console font.</summary>
	// typedef struct _CONSOLE_FONT_INFOEX { ULONG cbSize; DWORD nFont; COORD dwFontSize; UINT FontFamily; UINT FontWeight; WCHAR
	// FaceName[LF_FACESIZE]; } CONSOLE_FONT_INFOEX, *PCONSOLE_FONT_INFOEX;
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct CONSOLE_FONT_INFOEX()
	{
		/// <summary>The size of this structure, in bytes.</summary>
		public uint cbSize = (uint)Marshal.SizeOf<CONSOLE_FONT_INFOEX>();

		/// <summary>The index of the font in the system's console font table.</summary>
		public uint nFont;

		/// <summary>
		/// A <c>COORD</c> structure that contains the width and height of each character in the font, in logical units. The <c>X</c>
		/// member contains the width, while the <c>Y</c> member contains the height.
		/// </summary>
		public COORD dwFontSize;

		/// <summary>
		/// The font pitch and family. For information about the possible values for this member, see the description of the
		/// <c>tmPitchAndFamily</c> member of the <c>TEXTMETRIC</c> structure.
		/// </summary>
		public uint FontFamily;

		/// <summary>
		/// The font weight. The weight can range from 100 to 1000, in multiples of 100. For example, the normal weight is 400, while
		/// 700 is bold.
		/// </summary>
		public uint FontWeight;

		/// <summary>The name of the typeface (such as Courier or Arial).</summary>
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string FaceName = "";

		/// <summary>Gets an empty structure value with the <see cref="cbSize"/> field initialized to the correct value.</summary>
		public static readonly CONSOLE_FONT_INFOEX Default = new();
	}

	/// <summary>Contains information about the console history.</summary>
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[StructLayout(LayoutKind.Sequential)]
	public struct CONSOLE_HISTORY_INFO()
	{
		/// <summary>The size of the structure, in bytes. Set this member to sizeof(CONSOLE_HISTORY_INFO).</summary>
		public uint cbSize = (uint)Marshal.SizeOf<CONSOLE_HISTORY_INFO>();

		/// <summary>The number of commands kept in each history buffer.</summary>
		public uint HistoryBufferSize;

		/// <summary>The number of history buffers kept for this console process.</summary>
		public uint NumberOfHistoryBuffers;

		/// <summary>
		/// This parameter can be zero or HISTORY_NO_DUP_FLAG (0x1) to indicate duplicate entries will not be stored in the history buffer.
		/// </summary>
		public uint dwFlags;

		/// <summary>Gets an empty structure value with the <see cref="cbSize"/> field initialized to the correct value.</summary>
		public static readonly CONSOLE_HISTORY_INFO Default = new();
	}

	/// <summary>Contains information for a console read operation.</summary>
	// https://docs.microsoft.com/en-us/windows/console/console-readconsole-control typedef struct _CONSOLE_READCONSOLE_CONTROL { ULONG
	// nLength; ULONG nInitialChars; ULONG dwCtrlWakeupMask; ULONG dwControlKeyState; } CONSOLE_READCONSOLE_CONTROL, *PCONSOLE_READCONSOLE_CONTROL;
	[PInvokeData("ConsoleApi.h", MSDNShortId = "6a8451a6-d692-43af-88c4-972c4dc5e07c")]
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct CONSOLE_READCONSOLE_CONTROL()
	{
		/// <summary>The size of the structure. Set this member to sizeof(CONSOLE_READCONSOLE_CONTROL).</summary>
		public uint nLength = (uint)Marshal.SizeOf<CONSOLE_READCONSOLE_CONTROL>();

		/// <summary>
		/// The number of characters to skip (and thus preserve) before writing newly read input in the buffer passed to the ReadConsole
		/// function. This value must be less than the nNumberOfCharsToRead parameter of the ReadConsole function.
		/// </summary>
		public uint nInitialChars;

		/// <summary>A user-defined control character used to signal that the read is complete.</summary>
		public uint dwCtrlWakeupMask;

		/// <summary>The state of the control keys.</summary>
		public CONTROL_KEY_STATE dwControlKeyState;

		/// <summary>Gets an empty structure value with the <see cref="nLength"/> field initialized to the correct value.</summary>
		public static readonly CONSOLE_READCONSOLE_CONTROL Default = new();
	}

	/// <summary>Contains information about a console screen buffer.</summary>
	// typedef struct _CONSOLE_SCREEN_BUFFER_INFO { COORD dwSize; COORD dwCursorPosition; WORD wAttributes; SMALL_RECT srWindow; COORD
	// dwMaximumWindowSize; } CONSOLE_SCREEN_BUFFER_INFO;
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[StructLayout(LayoutKind.Sequential)]
	public struct CONSOLE_SCREEN_BUFFER_INFO
	{
		/// <summary>A <c>COORD</c> structure that contains the size of the console screen buffer, in character columns and rows.</summary>
		public COORD dwSize;

		/// <summary>A <c>COORD</c> structure that contains the column and row coordinates of the cursor in the console screen buffer.</summary>
		public COORD dwCursorPosition;

		/// <summary>
		/// The attributes of the characters written to a screen buffer by the <c>WriteFile</c> and <c>WriteConsole</c> functions, or
		/// echoed to a screen buffer by the <c>ReadFile</c> and <c>ReadConsole</c> functions. For more information, see Character Attributes.
		/// </summary>
		public CHARACTER_ATTRIBUTE wAttributes;

		/// <summary>
		/// A <c>SMALL_RECT</c> structure that contains the console screen buffer coordinates of the upper-left and lower-right corners
		/// of the display window.
		/// </summary>
		public SMALL_RECT srWindow;

		/// <summary>
		/// A <c>COORD</c> structure that contains the maximum size of the console window, in character columns and rows, given the
		/// current screen buffer size and font and the screen size.
		/// </summary>
		public COORD dwMaximumWindowSize;
	}

	/// <summary>Contains extended information about a console screen buffer.</summary>
	// typedef struct _CONSOLE_SCREEN_BUFFER_INFOEX { ULONG cbSize; COORD dwSize; COORD dwCursorPosition; WORD wAttributes; SMALL_RECT
	// srWindow; COORD dwMaximumWindowSize; WORD wPopupAttributes; BOOL bFullscreenSupported; COLORREF ColorTable[16]; }
	// CONSOLE_SCREEN_BUFFER_INFOEX, *PCONSOLE_SCREEN_BUFFER_INFOEX;
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[StructLayout(LayoutKind.Sequential)]
	public struct CONSOLE_SCREEN_BUFFER_INFOEX()
	{
		/// <summary>The size of this structure, in bytes.</summary>
		public uint cbSize = (uint)Marshal.SizeOf<CONSOLE_SCREEN_BUFFER_INFOEX>();

		/// <summary>A <c>COORD</c> structure that contains the size of the console screen buffer, in character columns and rows.</summary>
		public COORD dwSize;

		/// <summary>A <c>COORD</c> structure that contains the column and row coordinates of the cursor in the console screen buffer.</summary>
		public COORD dwCursorPosition;

		/// <summary>
		/// The attributes of the characters written to a screen buffer by the <c>WriteFile</c> and <c>WriteConsole</c> functions, or
		/// echoed to a screen buffer by the <c>ReadFile</c> and <c>ReadConsole</c> functions. For more information, see Character Attributes.
		/// </summary>
		public CHARACTER_ATTRIBUTE wAttributes;

		/// <summary>
		/// A <c>SMALL_RECT</c> structure that contains the console screen buffer coordinates of the upper-left and lower-right corners
		/// of the display window.
		/// </summary>
		public SMALL_RECT srWindow;

		/// <summary>
		/// A <c>COORD</c> structure that contains the maximum size of the console window, in character columns and rows, given the
		/// current screen buffer size and font and the screen size.
		/// </summary>
		public COORD dwMaximumWindowSize;

		/// <summary>The fill attribute for console pop-ups.</summary>
		public CHARACTER_ATTRIBUTE wPopupAttributes;

		/// <summary>If this member is TRUE, full-screen mode is supported; otherwise, it is not.</summary>
		[MarshalAs(UnmanagedType.Bool)]
		public bool bFullscreenSupported;

		/// <summary>An array of <c>COLORREF</c> values that describe the console's color settings.</summary>
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public COLORREF[] ColorTable = new COLORREF[16];

		/// <summary>Gets an empty structure value with the <see cref="cbSize"/> field initialized to the correct value.</summary>
		public static readonly CONSOLE_SCREEN_BUFFER_INFOEX Default = new();
	}

	/// <summary>Contains information for a console selection.</summary>
	// https://docs.microsoft.com/en-us/windows/console/console-selection-info-str
	// typedef struct _CONSOLE_SELECTION_INFO { DWORD dwFlags; COORD dwSelectionAnchor; SMALL_RECT srSelection; } CONSOLE_SELECTION_INFO, *PCONSOLE_SELECTION_INFO;
	[PInvokeData("ConsoleApi3.h")]
	[StructLayout(LayoutKind.Sequential)]
	public struct CONSOLE_SELECTION_INFO
	{
		/// <summary>
		/// <para>The selection indicator. This member can be one or more of the following values.</para>
		/// <para>
		/// <list type="table">
		/// <listheader>
		/// <term>Value</term>
		/// <term>Meaning</term>
		/// </listheader>
		/// <item>
		/// <term>CONSOLE_MOUSE_DOWN 0x0008</term>
		/// <term>Mouse is down</term>
		/// </item>
		/// <item>
		/// <term>CONSOLE_MOUSE_SELECTION 0x0004</term>
		/// <term>Selecting with the mouse</term>
		/// </item>
		/// <item>
		/// <term>CONSOLE_NO_SELECTION 0x0000</term>
		/// <term>No selection</term>
		/// </item>
		/// <item>
		/// <term>CONSOLE_SELECTION_IN_PROGRESS 0x0001</term>
		/// <term>Selection has begun</term>
		/// </item>
		/// <item>
		/// <term>CONSOLE_SELECTION_NOT_EMPTY 0x0002</term>
		/// <term>Selection rectangle is not empty</term>
		/// </item>
		/// </list>
		/// </para>
		/// </summary>
		public CONSOLE_SELECTION dwFlags;

		/// <summary>A <c>COORD</c> structure that specifies the selection anchor, in characters.</summary>
		public COORD dwSelectionAnchor;

		/// <summary>A <c>SMALL_RECT</c> structure that specifies the selection rectangle.</summary>
		public SMALL_RECT srSelection;
	}

	/// <summary>
	/// Defines the coordinates of a character cell in a console screen buffer. The origin of the coordinate system (0,0) is at the top,
	/// left cell of the buffer.
	/// </summary>
	/// <remarks>Initializes a new instance of the <see cref="COORD"/> struct.</remarks>
	/// <param name="x">The horizontal coordinate or column value.</param>
	/// <param name="y">The vertical coordinate or row value.</param>
	// typedef struct _COORD { SHORT X; SHORT Y; } COORD, *PCOORD;
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[DebuggerDisplay("{X}, {Y}")]
	[StructLayout(LayoutKind.Sequential, Pack = 2)]
	public struct COORD(int x, int y)
	{
		/// <summary>The horizontal coordinate or column value. The units depend on the function call.</summary>
		public short X = (short)x;

		/// <summary>The vertical coordinate or row value. The units depend on the function call.</summary>
		public short Y = (short)y;

		/// <summary>Converts to string.</summary>
		/// <returns>A <see cref="string"/> that represents this instance.</returns>
		public override readonly string ToString() => $"X={X},Y={Y}";

		/// <summary>Represents an empty instance of COORD with both X and Y values set to 0.</summary>
		public static readonly COORD Empty = default;
	}

	/// <summary>
	/// Describes a focus event in a console <c>INPUT_RECORD</c> structure. These events are used internally and should be ignored.
	/// </summary>
	// typedef struct _FOCUS_EVENT_RECORD { BOOL bSetFocus; } FOCUS_EVENT_RECORD;
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[StructLayout(LayoutKind.Sequential)]
	public struct FOCUS_EVENT_RECORD
	{
		/// <summary>Reserved.</summary>
		public BOOL bSetFocus;
	}

	/// <summary>
	/// Describes an input event in the console input buffer. These records can be read from the input buffer by using the
	/// <c>ReadConsoleInput</c> or <c>PeekConsoleInput</c> function, or written to the input buffer by using the
	/// <c>WriteConsoleInput</c> function.
	/// </summary>
	// typedef struct _INPUT_RECORD { WORD EventType; union { KEY_EVENT_RECORD KeyEvent; MOUSE_EVENT_RECORD MouseEvent;
	// WINDOW_BUFFER_SIZE_RECORD WindowBufferSizeEvent; MENU_EVENT_RECORD MenuEvent; FOCUS_EVENT_RECORD FocusEvent; } Event; } INPUT_RECORD;
	[PInvokeData("Wincon.h", MSDNShortId = "a46ba7fd-097a-455d-96ac-13aa01e11dc1")]
	[StructLayout(LayoutKind.Sequential)]
	public struct INPUT_RECORD
	{
		/// <summary>
		/// <para>A handle to the type of input event and the event record stored in the <c>Event</c> member.</para>
		/// <para>This member can be one of the following values.</para>
		/// <para>
		/// <list type="table">
		/// <listheader>
		/// <term>Value</term>
		/// <term>Meaning</term>
		/// </listheader>
		/// <item>
		/// <term>FOCUS_EVENT 0x0010</term>
		/// <term>The Event member contains a FOCUS_EVENT_RECORD structure. These events are used internally and should be ignored.</term>
		/// </item>
		/// <item>
		/// <term>KEY_EVENT 0x0001</term>
		/// <term>The Event member contains a KEY_EVENT_RECORD structure with information about a keyboard event.</term>
		/// </item>
		/// <item>
		/// <term>MENU_EVENT 0x0008</term>
		/// <term>The Event member contains a MENU_EVENT_RECORD structure. These events are used internally and should be ignored.</term>
		/// </item>
		/// <item>
		/// <term>MOUSE_EVENT 0x0002</term>
		/// <term>The Event member contains a MOUSE_EVENT_RECORD structure with information about a mouse movement or button press event.</term>
		/// </item>
		/// <item>
		/// <term>WINDOW_BUFFER_SIZE_EVENT 0x0004</term>
		/// <term>
		/// The Event member contains a WINDOW_BUFFER_SIZE_RECORD structure with information about the new size of the console screen buffer.
		/// </term>
		/// </item>
		/// </list>
		/// </para>
		/// </summary>
		public EVENT_TYPE EventType;

		private readonly ushort pad;

		/// <summary>The event information. The format of this member depends on the event type specified by the EventType member.</summary>
		public INPUT_RECORD_EVENT Event;

		/// <summary>The event information. The format of this member depends on the event type specified by the EventType member.</summary>
		[StructLayout(LayoutKind.Explicit, Size = 16)]
		public struct INPUT_RECORD_EVENT
		{
			/// <summary>The key event</summary>
			[FieldOffset(0)]
			public KEY_EVENT_RECORD KeyEvent;

			/// <summary>The mouse event</summary>
			[FieldOffset(0)]
			public MOUSE_EVENT_RECORD MouseEvent;

			/// <summary>The window buffer size event</summary>
			[FieldOffset(0)]
			public WINDOW_BUFFER_SIZE_RECORD WindowBufferSizeEvent;

			/// <summary>The menu event</summary>
			[FieldOffset(0)]
			public MENU_EVENT_RECORD MenuEvent;

			/// <summary>The focus event</summary>
			[FieldOffset(0)]
			public FOCUS_EVENT_RECORD FocusEvent;
		}

		/// <summary>Creates a new <see cref="INPUT_RECORD"/> with key event information.</summary>
		/// <param name="keyDown">
		/// If the key is pressed, this member is <c>TRUE</c>. Otherwise, this member is <c>FALSE</c> (the key is released).
		/// </param>
		/// <param name="virtualKeyCode">A virtual-key code that identifies the given key in a device-independent manner.</param>
		/// <param name="virtualScanCode">
		/// The virtual scan code of the given key that represents the device-dependent value generated by the keyboard hardware.
		/// </param>
		/// <param name="unicodeChar">Translated Unicode character.</param>
		/// <param name="ctrlKeys">The state of the control keys.</param>
		/// <param name="repeatCount">The repeat count, which indicates that a key is being held down.</param>
		/// <returns>A <see cref="INPUT_RECORD"/> value.</returns>
		public static INPUT_RECORD CreateKeyEventRecord(bool keyDown, ushort virtualKeyCode, ushort virtualScanCode, char unicodeChar,
			CONTROL_KEY_STATE ctrlKeys = CONTROL_KEY_STATE.NONE, ushort repeatCount = 1) =>
			new()
			{
				EventType = EVENT_TYPE.KEY_EVENT,
				Event = new INPUT_RECORD_EVENT
				{
					KeyEvent = new KEY_EVENT_RECORD
					{
						bKeyDown = keyDown,
						wRepeatCount = repeatCount,
						wVirtualKeyCode = virtualKeyCode,
						wVirtualScanCode = virtualScanCode,
						uChar = unicodeChar,
						dwControlKeyState = ctrlKeys
					}
				}
			};
	}

	/// <summary>Describes a keyboard input event in a console <c>INPUT_RECORD</c> structure.</summary>
	// typedef struct _KEY_EVENT_RECORD { BOOL bKeyDown; WORD wRepeatCount; WORD wVirtualKeyCode; WORD wVirtualScanCode; union { WCHAR
	// UnicodeChar; CHAR AsciiChar; } uChar; DWORD dwControlKeyState; } KEY_EVENT_RECORD;
	[PInvokeData("Wincon.h", MSDNShortId = "b3fed86b-84ef-48e4-97e1-cb3d65f714a7")]
	[StructLayout(LayoutKind.Explicit, CharSet = CharSet.Auto)]
	public struct KEY_EVENT_RECORD
	{
		/// <summary>If the key is pressed, this member is <c>TRUE</c>. Otherwise, this member is <c>FALSE</c> (the key is released).</summary>
		[FieldOffset(0), MarshalAs(UnmanagedType.Bool)]
		public bool bKeyDown;

		/// <summary>
		/// The repeat count, which indicates that a key is being held down. For example, when a key is held down, you might get five
		/// events with this member equal to 1, one event with this member equal to 5, or multiple events with this member greater than
		/// or equal to 1.
		/// </summary>
		[FieldOffset(4), MarshalAs(UnmanagedType.U2)]
		public ushort wRepeatCount;

		/// <summary>A virtual-key code that identifies the given key in a device-independent manner.</summary>
		[FieldOffset(6), MarshalAs(UnmanagedType.U2)]
		public ushort wVirtualKeyCode;

		/// <summary>
		/// The virtual scan code of the given key that represents the device-dependent value generated by the keyboard hardware.
		/// </summary>
		[FieldOffset(8), MarshalAs(UnmanagedType.U2)]
		public ushort wVirtualScanCode;

		/// <summary>Translated Unicode character.</summary>
		[FieldOffset(10)]
		public char uChar;

		/// <summary>
		/// <para>The state of the control keys. This member can be one or more of the following values.</para>
		/// <para>
		/// <list type="table">
		/// <listheader>
		/// <term>Value</term>
		/// <term>Meaning</term>
		/// </listheader>
		/// <item>
		/// <term>CAPSLOCK_ON 0x0080</term>
		/// <term>The CAPS LOCK light is on.</term>
		/// </item>
		/// <item>
		/// <term>ENHANCED_KEY 0x0100</term>
		/// <term>The key is enhanced.</term>
		/// </item>
		/// <item>
		/// <term>LEFT_ALT_PRESSED 0x0002</term>
		/// <term>The left ALT key is pressed.</term>
		/// </item>
		/// <item>
		/// <term>LEFT_CTRL_PRESSED 0x0008</term>
		/// <term>The left CTRL key is pressed.</term>
		/// </item>
		/// <item>
		/// <term>NUMLOCK_ON 0x0020</term>
		/// <term>The NUM LOCK light is on.</term>
		/// </item>
		/// <item>
		/// <term>RIGHT_ALT_PRESSED 0x0001</term>
		/// <term>The right ALT key is pressed.</term>
		/// </item>
		/// <item>
		/// <term>RIGHT_CTRL_PRESSED 0x0004</term>
		/// <term>The right CTRL key is pressed.</term>
		/// </item>
		/// <item>
		/// <term>SCROLLLOCK_ON 0x0040</term>
		/// <term>The SCROLL LOCK light is on.</term>
		/// </item>
		/// <item>
		/// <term>SHIFT_PRESSED 0x0010</term>
		/// <term>The SHIFT key is pressed.</term>
		/// </item>
		/// </list>
		/// </para>
		/// </summary>
		[FieldOffset(12), MarshalAs(UnmanagedType.U4)]
		public CONTROL_KEY_STATE dwControlKeyState;
	}

	/// <summary>
	/// Describes a menu event in a console <c>INPUT_RECORD</c> structure. These events are used internally and should be ignored.
	/// </summary>
	// typedef struct _MENU_EVENT_RECORD { UINT dwCommandId; } MENU_EVENT_RECORD, *PMENU_EVENT_RECORD;
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[StructLayout(LayoutKind.Sequential)]
	public struct MENU_EVENT_RECORD
	{
		/// <summary>Reserved.</summary>
		public uint dwCommandId;
	}

	/// <summary>Describes a mouse input event in a console <c>INPUT_RECORD</c> structure.</summary>
	// typedef struct _MOUSE_EVENT_RECORD { COORD dwMousePosition; DWORD dwButtonState; DWORD dwControlKeyState; DWORD dwEventFlags; } MOUSE_EVENT_RECORD;
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	public struct MOUSE_EVENT_RECORD
	{
		/// <summary>
		/// A <c>COORD</c> structure that contains the location of the cursor, in terms of the console screen buffer's character-cell coordinates.
		/// </summary>
		public COORD dwMousePosition;

		/// <summary>
		/// <para>
		/// The status of the mouse buttons. The least significant bit corresponds to the leftmost mouse button. The next least
		/// significant bit corresponds to the rightmost mouse button. The next bit indicates the next-to-leftmost mouse button. The
		/// bits then correspond left to right to the mouse buttons. A bit is 1 if the button was pressed.
		/// </para>
		/// <para>The following constants are defined for the first five mouse buttons.</para>
		/// <para>
		/// <list type="table">
		/// <listheader>
		/// <term>Value</term>
		/// <term>Meaning</term>
		/// </listheader>
		/// <item>
		/// <term>FROM_LEFT_1ST_BUTTON_PRESSED 0x0001</term>
		/// <term>The leftmost mouse button.</term>
		/// </item>
		/// <item>
		/// <term>FROM_LEFT_2ND_BUTTON_PRESSED 0x0004</term>
		/// <term>The second button from the left.</term>
		/// </item>
		/// <item>
		/// <term>FROM_LEFT_3RD_BUTTON_PRESSED 0x0008</term>
		/// <term>The third button from the left.</term>
		/// </item>
		/// <item>
		/// <term>FROM_LEFT_4TH_BUTTON_PRESSED 0x0010</term>
		/// <term>The fourth button from the left.</term>
		/// </item>
		/// <item>
		/// <term>RIGHTMOST_BUTTON_PRESSED 0x0002</term>
		/// <term>The rightmost mouse button.</term>
		/// </item>
		/// </list>
		/// </para>
		/// </summary>
		public MOUSE_BUTTON_STATE dwButtonState;

		/// <summary>
		/// <para>The state of the control keys. This member can be one or more of the following values.</para>
		/// <para>
		/// <list type="table">
		/// <listheader>
		/// <term>Value</term>
		/// <term>Meaning</term>
		/// </listheader>
		/// <item>
		/// <term>CAPSLOCK_ON 0x0080</term>
		/// <term>The CAPS LOCK light is on.</term>
		/// </item>
		/// <item>
		/// <term>ENHANCED_KEY 0x0100</term>
		/// <term>The key is enhanced.</term>
		/// </item>
		/// <item>
		/// <term>LEFT_ALT_PRESSED 0x0002</term>
		/// <term>The left ALT key is pressed.</term>
		/// </item>
		/// <item>
		/// <term>LEFT_CTRL_PRESSED 0x0008</term>
		/// <term>The left CTRL key is pressed.</term>
		/// </item>
		/// <item>
		/// <term>NUMLOCK_ON 0x0020</term>
		/// <term>The NUM LOCK light is on.</term>
		/// </item>
		/// <item>
		/// <term>RIGHT_ALT_PRESSED 0x0001</term>
		/// <term>The right ALT key is pressed.</term>
		/// </item>
		/// <item>
		/// <term>RIGHT_CTRL_PRESSED 0x0004</term>
		/// <term>The right CTRL key is pressed.</term>
		/// </item>
		/// <item>
		/// <term>SCROLLLOCK_ON 0x0040</term>
		/// <term>The SCROLL LOCK light is on.</term>
		/// </item>
		/// <item>
		/// <term>SHIFT_PRESSED 0x0010</term>
		/// <term>The SHIFT key is pressed.</term>
		/// </item>
		/// </list>
		/// </para>
		/// </summary>
		public CONTROL_KEY_STATE dwControlKeyState;

		/// <summary>
		/// <para>
		/// The type of mouse event. If this value is zero, it indicates a mouse button being pressed or released. Otherwise, this
		/// member is one of the following values.
		/// </para>
		/// <para>
		/// <list type="table">
		/// <listheader>
		/// <term>Value</term>
		/// <term>Meaning</term>
		/// </listheader>
		/// <item>
		/// <term>DOUBLE_CLICK 0x0002</term>
		/// <term>
		/// The second click (button press) of a double-click occurred. The first click is returned as a regular button-press event.
		/// </term>
		/// </item>
		/// <item>
		/// <term>MOUSE_HWHEELED 0x0008</term>
		/// <term>
		/// The horizontal mouse wheel was moved. If the high word of the dwButtonState member contains a positive value, the wheel was
		/// rotated to the right. Otherwise, the wheel was rotated to the left.
		/// </term>
		/// </item>
		/// <item>
		/// <term>MOUSE_MOVED 0x0001</term>
		/// <term>A change in mouse position occurred.</term>
		/// </item>
		/// <item>
		/// <term>MOUSE_WHEELED 0x0004</term>
		/// <term>
		/// The vertical mouse wheel was moved. If the high word of the dwButtonState member contains a positive value, the wheel was
		/// rotated forward, away from the user. Otherwise, the wheel was rotated backward, toward the user.
		/// </term>
		/// </item>
		/// </list>
		/// </para>
		/// </summary>
		public MOUSE_EVENT_FLAG dwEventFlags;
	}

	/// <summary>Defines the coordinates of the upper left and lower right corners of a rectangle.</summary>
	/// <remarks>Initializes a new instance of the <see cref="SMALL_RECT"/> struct.</remarks>
	/// <param name="left">The x-coordinate of the upper left corner of the rectangle.</param>
	/// <param name="top">The y-coordinate of the upper left corner of the rectangle.</param>
	/// <param name="right">The x-coordinate of the lower right corner of the rectangle.</param>
	/// <param name="bottom">The y-coordinate of the lower right corner of the rectangle.</param>
	// typedef struct _SMALL_RECT { SHORT Left; SHORT Top; SHORT Right; SHORT Bottom; } SMALL_RECT;
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[StructLayout(LayoutKind.Sequential)]
	public struct SMALL_RECT(short left, short top, short right, short bottom)
	{
		/// <summary>The x-coordinate of the upper left corner of the rectangle.</summary>
		public short Left = left;

		/// <summary>The y-coordinate of the upper left corner of the rectangle.</summary>
		public short Top = top;

		/// <summary>The x-coordinate of the lower right corner of the rectangle.</summary>
		public short Right = right;

		/// <summary>The y-coordinate of the lower right corner of the rectangle.</summary>
		public short Bottom = bottom;

		/// <summary>Converts to string.</summary>
		/// <returns>A <see cref="string"/> that represents this instance.</returns>
		public override readonly string ToString() => $"L={Left},R={Right},T={Top},B={Bottom}";
	}

	/// <summary>Describes a change in the size of the console screen buffer.</summary>
	// typedef struct _WINDOW_BUFFER_SIZE_RECORD { COORD dwSize; } WINDOW_BUFFER_SIZE_RECORD;
	[PInvokeData("Wincon.h", MSDNShortId = "")]
	[StructLayout(LayoutKind.Sequential)]
	public struct WINDOW_BUFFER_SIZE_RECORD
	{
		/// <summary>
		/// A <c>COORD</c> structure that contains the size of the console screen buffer, in character cell columns and rows.
		/// </summary>
		public COORD dwSize;
	}
}