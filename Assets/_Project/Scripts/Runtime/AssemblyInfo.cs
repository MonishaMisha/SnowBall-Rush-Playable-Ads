using System.Runtime.CompilerServices;

// Lets EditMode tests raise GameEvents directly instead of driving a whole run to get one event.
[assembly: InternalsVisibleTo("SnowballRush.Tests.EditMode")]
