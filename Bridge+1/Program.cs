namespace Bridge_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IDevice tv = new TV();
            IDevice radio = new Radio();

            RemoteControle tvRemote = new RemoteControle(tv);
            RemoteControle radioRemote = new RemoteControle(radio);

            tvRemote.TogglePower();
            tvRemote.VolumeUP();
            tvRemote.VolumeUP();
            tvRemote.VolumeUP();
            tvRemote.VolumeUP();
            tvRemote.VolumeUP();

            tvRemote.VolumeDown();
            tvRemote.VolumeDown();
            tvRemote.VolumeDown();
            tvRemote.VolumeDown();
            tvRemote.VolumeDown();
            tvRemote.TogglePower();
            tvRemote.TogglePower();
            tvRemote.TogglePower();


            radioRemote.TogglePower();
            radioRemote.VolumeUP();
            radioRemote.VolumeUP();
            radioRemote.VolumeUP();
            radioRemote.VolumeDown();

            AdvancedRemoteControle advancedRemoteRadio = new AdvancedRemoteControle(radio);
            AdvancedRemoteControle advancedRemoteTV = new AdvancedRemoteControle(tv);

            advancedRemoteRadio.Mute();
            advancedRemoteTV.Mute();

        }
    }
}
