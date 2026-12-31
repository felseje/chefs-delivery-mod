namespace ChefsDelivery.Helpers;

using StardewValley;
using StardewValley.Buffs;
using StardewValley.Menus;
using StardewValley.GameData;

/// <summary>
/// Gerencia o bônus e a música do cavalo enquanto o jogador está montado
/// com um prato ativo qualificante.
/// </summary>
internal sealed class HorseMusicHelper
{
    private const int ExtraHorseSpeed = 7;
    private const int FadeOutTicks = 15; // 60 ticks = 1 segundo

    private readonly string _horseCueId;
    private readonly string _horseBuffId;

    private bool _horseMusicActive;
    private int _fadeTicksLeft;

    public HorseMusicHelper(string horseCueId, string horseBuffId)
    {
        _horseCueId = horseCueId;
        _horseBuffId = horseBuffId;
    }

    public void Update(bool shouldHaveBonus, bool enableHorseMusic, Farmer player)
    {
        bool hasBonus = player.hasBuff(_horseBuffId);

        if (shouldHaveBonus && !hasBonus)
        {
            ApplyHorseBuff(player);
        }
        else if (!shouldHaveBonus && hasBonus)
        {
            RemoveHorseBuff(player);
        }

        if (shouldHaveBonus && enableHorseMusic)
        {
            EnsureHorseMusicPlaying();
        }
        else
        {
            FadeOutHorseMusic();
        }
    }

    public void Stop()
    {
        StopHorseMusic();
    }

    private void ApplyHorseBuff(Farmer player)
    {
        player.applyBuff(new Buff(
            id: _horseBuffId,
            duration: Buff.ENDLESS,
            effects: new BuffEffects { Speed = { ExtraHorseSpeed } })
        {
            visible = false
        });
    }

    private void RemoveHorseBuff(Farmer player)
    {
        player.buffs.Remove(_horseBuffId);
    }

    private void EnsureHorseMusicPlaying()
    {
        if (_horseMusicActive)
        {
            // Montou de novo no meio do fade: volta ao volume cheio.
            if (_fadeTicksLeft > 0)
            {
                _fadeTicksLeft = 0;
                SetHorseMusicVolume(1f);
            }

            return;
        }

        Game1.changeMusicTrack(_horseCueId, track_interruptable: false, MusicContext.MusicPlayer);
        _horseMusicActive = true;
    }

    private void FadeOutHorseMusic()
    {
        if (!_horseMusicActive)
        {
            return;
        }

        if (_fadeTicksLeft == 0)
        {
            _fadeTicksLeft = FadeOutTicks;
        }

        _fadeTicksLeft--;
        SetHorseMusicVolume(_fadeTicksLeft / (float)FadeOutTicks);

        if (_fadeTicksLeft == 0)
        {
            StopHorseMusic();
        }
    }

    private void SetHorseMusicVolume(float volume)
    {
        // Só mexe no volume se a faixa tocando for a do cavalo.
        if (Game1.currentSong is { } song && song.Name == _horseCueId)
        {
            song.Volume = volume;
        }
    }

    private void StopHorseMusic()
    {
        if (!_horseMusicActive)
        {
            return;
        }

        Game1.stopMusicTrack(MusicContext.MusicPlayer);
        _horseMusicActive = false;
        _fadeTicksLeft = 0;
    }
}
