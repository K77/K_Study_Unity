using System.IO;
using JetBrains.Annotations;

namespace MF.Art.Game
{
    public class AbFileStream : FileStream
    {
        private byte _key;
        public AbFileStream([NotNull] string path, byte key, FileMode mode) : base(path, mode)
        {
            _key = key;
        }

        public AbFileStream([NotNull] string path, byte key, FileMode mode, FileAccess access) : base(path, mode, access)
        {
            _key = key;
        }

        public override void Write(byte[] array, int offset, int count)
        {
            for (var i = 0; i < array.Length; i++)
            {
                array[i] ^= _key;
            }
            base.Write(array, offset, count);
        }

        public override int Read(byte[] array, int offset, int count)
        {
            var index = base.Read(array, offset, count);

            for (var i = 0; i < array.Length; i++)
            {
                array[i] ^= _key;
            }

            return index;
        }
    }
}