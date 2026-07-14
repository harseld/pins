using System.Runtime.CompilerServices;

// Allow the PolarAlignment plugin to call internal INDI helpers
// (RegisterDevice / UnregisterDevice) needed by OATAlignmentDevice.
[assembly: InternalsVisibleTo("NINA.Plugins.PolarAlignment")]
