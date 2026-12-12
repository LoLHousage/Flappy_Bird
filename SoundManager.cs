using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Flappy_Bird.Options;

namespace Flappy_Bird
{
    /// <summary>
    /// Управляет фоновой музыкой и звуковыми эффектами игры.
    /// </summary>
    public class SoundManager
    {
        private SoundPlayer musicPlayer;
        private MemoryStream musicStream;
        private Dictionary<string, SoundPlayer> effects = new Dictionary<string, SoundPlayer>();
        private List<MemoryStream> effectStreams = new List<MemoryStream>();

        private string folderPath;
        private bool isMusicPlaying = false;

        /// <summary>
        /// Конструктор менеджера звука. Задает путь к папке с музыкой и загружает звуки.
        /// </summary>
        public SoundManager()
        {
            folderPath = Path.Combine(Application.StartupPath, "Music");
            ReloadSounds();
        }
        /// <summary>
        /// Обновляет громкость звуков. Перезагружает все аудиофайлы с новой громкостью и возобновляет музыку, если она играла.
        /// </summary>
        public void UpdateVolume()
        {
            bool wasPlaying = isMusicPlaying;
            ReloadSounds(); // Перезагружаем звуки с новой громкостью
            if (wasPlaying)
            {
                StartMusic(); // Если музыка играла, запускаем её снова
            }
        }
        /// <summary>
        /// Загружает музыку и звуковые эффекты из папки Music, применяя к ним громкость.
        /// </summary>
        private void ReloadSounds()
        {
            StopMusic();
            if (musicStream != null) musicStream.Dispose();
            foreach (var stream in effectStreams) stream.Dispose();
            effects.Clear();
            effectStreams.Clear();

            int volume = GlobalSettings.Current.Volume;

            // 1. Загрузка музыки
            string musicPath = Path.Combine(folderPath, "Fon_Music.wav");
            if (File.Exists(musicPath))
            {
                byte[] musicData = File.ReadAllBytes(musicPath);
                byte[] adjustedMusic = ApplyVolume(musicData, volume);
                musicStream = new MemoryStream(adjustedMusic);
                musicPlayer = new SoundPlayer(musicStream);
                musicPlayer.Load();
            }
            else
            {
                MessageBox.Show("Файл музыки НЕ НАЙДЕН по пути: " + musicPath);
            }

            // 2. Загрузка звуков
            string flyPath = Path.Combine(folderPath, "Bird_fly.wav");
            if (File.Exists(flyPath))
            {
                byte[] data = File.ReadAllBytes(flyPath);
                MemoryStream stream = new MemoryStream(ApplyVolume(data, volume));
                SoundPlayer player = new SoundPlayer(stream);
                player.Load();
                effects["fly"] = player;
                effectStreams.Add(stream);
            }
            else { MessageBox.Show("Файл Bird_fly НЕ НАЙДЕН: " + flyPath); }

            string coinPath = Path.Combine(folderPath, "coin_point.wav");
            if (File.Exists(coinPath))
            {
                byte[] data = File.ReadAllBytes(coinPath);
                MemoryStream stream = new MemoryStream(ApplyVolume(data, volume));
                SoundPlayer player = new SoundPlayer(stream);
                player.Load();
                effects["coin"] = player;
                effectStreams.Add(stream);
            }
            else { MessageBox.Show("Файл coin_point НЕ НАЙДЕН: " + coinPath); }

            string diePath = Path.Combine(folderPath, "Bird_die.wav");
            if (File.Exists(diePath))
            {
                byte[] data = File.ReadAllBytes(diePath);
                MemoryStream stream = new MemoryStream(ApplyVolume(data, volume));
                SoundPlayer player = new SoundPlayer(stream);
                player.Load();
                effects["die"] = player;
                effectStreams.Add(stream);
            }
            else { MessageBox.Show("Файл Bird_die НЕ НАЙДЕН: " + diePath); }
        }

        private void LoadEffect(string fileName, string key, int volume)
        {
            try
            {
                string path = Path.Combine(folderPath, fileName + ".wav");
                if (!File.Exists(path)) return;

                byte[] data = File.ReadAllBytes(path);
                byte[] adjustedData = ApplyVolume(data, volume);
                MemoryStream stream = new MemoryStream(adjustedData);

                SoundPlayer player = new SoundPlayer(stream);
                player.Load();
                effects[key] = player;
                effectStreams.Add(stream);
            }
            catch { }
        }

        /// <summary>
        /// Изменяет громкость WAV-файла путем математической корректировки байтов.
        /// </summary>
        /// <returns>Массив байтов с измененной громкостью.</returns>
        private byte[] ApplyVolume(byte[] data, int volume)
        {
            byte[] result = (byte[])data.Clone();
            int offset = 44; // По умолчанию 44

            for (int i = 12; i < result.Length - 4; i++)
            {
                if (result[i] == 'd' && result[i + 1] == 'a' && result[i + 2] == 't' && result[i + 3] == 'a')
                {
                    offset = i + 8;
                    break;
                }
            }

            // Если громкость 100% — просто возвращаем оригинал (чтобы точно работало)
            if (volume >= 100) return result;

            // Защита от нуля (чтобы не было деления на 0)
            int percent = Math.Max(1, Math.Min(100, volume));

            for (int i = offset; i + 1 < result.Length; i += 2)
            {
                short sample = BitConverter.ToInt16(result, i);
                int adjusted = sample * percent / 100;

                if (adjusted > short.MaxValue) adjusted = short.MaxValue;
                if (adjusted < short.MinValue) adjusted = short.MinValue;

                byte[] bytes = BitConverter.GetBytes((short)adjusted);
                result[i] = bytes[0];
                result[i + 1] = bytes[1];
            }
            return result;
        }
        /// <summary>
        /// Запускает фоновую музыку в режиме бесконечного повторения.
        /// </summary>
        public void StartMusic()
        {
            if (musicPlayer != null && GlobalSettings.Current.Volume > 0)
            {
                musicPlayer.PlayLooping();
                isMusicPlaying = true;
            }
        }
        /// <summary>
        /// Останавливает фоновую музыку.
        /// </summary>
        public void StopMusic()
        {
            if (musicPlayer != null)
            {
                musicPlayer.Stop();
                isMusicPlaying = false;
            }
        }
        /// <summary>
        /// Воспроизводит звуковой эффект по его имени (например, "fly", "coin", "die").
        /// </summary>
        public void Play(string eventName)
        {
            if (GlobalSettings.Current.Volume <= 0) return;
            if (effects.TryGetValue(eventName, out SoundPlayer player))
            {
                player.Play();
            }
        }
        /// <summary>
        /// Останавливает все звуки и освобождает выделенные ресурсы (потоки).
        /// </summary>
        public void Dispose()
        {
            StopMusic();
            foreach (var player in effects.Values) player.Stop();
            if (musicStream != null) musicStream.Dispose();
            foreach (var stream in effectStreams) stream.Dispose();
        }
    }
}
