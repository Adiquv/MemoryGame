using System.Media;

namespace MemoryGame.Services
{
    public class AudioService
    {
        public void PlayCardOpen() => SystemSounds.Hand.Play();
        public void PlayMatch() => SystemSounds.Exclamation.Play();
        public void PlayMismatch() => SystemSounds.Beep.Play();
        public void PlayWrongClick() => SystemSounds.Asterisk.Play();
    }
}