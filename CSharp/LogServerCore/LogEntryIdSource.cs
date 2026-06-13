using Core.Timing;

namespace LogServer
{
    public class LogEntryIdSource
    {
        private long _CurrentMillisecondsUTC;
        private long _CurrentNEntryForMillisecondsUTC;
        public virtual long NextId()
        {
            lock (this) {
                while (true) {
                    long millisecondsNow = TimeHelper.MillisecondsNow;
                    if (millisecondsNow != _CurrentMillisecondsUTC) {
                        _CurrentMillisecondsUTC = millisecondsNow;
                        _CurrentNEntryForMillisecondsUTC = 0;
                        return millisecondsNow*100;
                    }
                    if (_CurrentNEntryForMillisecondsUTC >= 100) {
                        Thread.Sleep(1);
                        continue;
                    }
                    return (millisecondsNow * 100) + (++_CurrentNEntryForMillisecondsUTC);
                }
            }
        }
    }
}
