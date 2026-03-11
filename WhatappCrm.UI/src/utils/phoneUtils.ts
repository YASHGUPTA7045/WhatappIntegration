export const normalizePhone = (phoneNumber: string): string => {
    if (!phoneNumber) return '';

    // Remove all non-digit characters
    const digitsOnly = phoneNumber.replace(/\D/g, '');

    // If it's exactly 10 digits, assume country code 91
    if (digitsOnly.length === 10) {
        return `+91${digitsOnly}`;
    }

    return `+${digitsOnly}`;
};
