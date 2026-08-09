namespace zinXApp.Services;

/// <summary>
/// Hashes and verifies 4-digit PINs. PINs are never stored or compared as plain text.
/// </summary>
public interface IPinHasher
{
    string Hash(string pin);
    bool Verify(string pin, string hash);
}
