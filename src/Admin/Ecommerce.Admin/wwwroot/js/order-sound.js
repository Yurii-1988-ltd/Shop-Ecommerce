window.orderSound = {
    _ctx: null,

    _getContext() {
        const AudioCtx = window.AudioContext || window.webkitAudioContext;
        if (!AudioCtx) {
            return null;
        }

        if (!this._ctx) {
            this._ctx = new AudioCtx();
        }

        return this._ctx;
    },

    // Вызывается по клику на «Включить звук»
    async enable() {
        const ctx = this._getContext();
        if (!ctx) {
            return false;
        }

        if (ctx.state === "suspended") {
            await ctx.resume();
        }

        this._playPattern(ctx, 0.02);
        return ctx.state === "running";
    },

    // Вызывается по клику на «Проверить звук»
    async test() {
        const ctx = this._getContext();
        if (!ctx) {
            return false;
        }

        if (ctx.state === "suspended") {
            await ctx.resume();
        }

        this._playPattern(ctx, 0.18);
        return ctx.state === "running";
    },

    // Вызывается при приходе нового заказа через SignalR
    async playNewOrder() {
        try {
            const ctx = this._getContext();
            if (!ctx) {
                return false;
            }

            if (ctx.state === "suspended") {
                await ctx.resume();
            }

            if (ctx.state !== "running") {
                return false;
            }

            this._playPattern(ctx, 0.18);
            return true;
        } catch {
            return false;
        }
    },

    _playPattern(ctx, peakGain) {
        const now = ctx.currentTime;
        this._playTone(ctx, 880, now, 0.14, peakGain);
        this._playTone(ctx, 1174.66, now + 0.16, 0.22, peakGain);
    },

    _playTone(ctx, frequency, startTime, duration, peakGain) {
        const osc = ctx.createOscillator();
        const gain = ctx.createGain();

        osc.type = "sine";
        osc.frequency.setValueAtTime(frequency, startTime);

        gain.gain.setValueAtTime(0.0001, startTime);
        gain.gain.exponentialRampToValueAtTime(peakGain, startTime + 0.02);
        gain.gain.exponentialRampToValueAtTime(0.0001, startTime + duration);

        osc.connect(gain);
        gain.connect(ctx.destination);

        osc.start(startTime);
        osc.stop(startTime + duration + 0.03);
    }
};