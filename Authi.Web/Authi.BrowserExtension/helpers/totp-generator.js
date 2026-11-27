import { Wasm } from '/helpers/wasm.js';

const updateMs = 30000;

export const TotpGenerator = {
    getRemainingMs() {
        return updateMs - (Date.now() % updateMs);
    },

    getUpdateMs() {
        return updateMs;
    },

    async calculateTotpAsync(secret) {
        try {
            const wasm = await Wasm.initAsync();
            return wasm.totpGenerator.calculate(secret);
        } catch (error) {
            console.warn('Can\'t calculate totp: ' + error);
            return null;
        }
    }
}
