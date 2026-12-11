import { roleGuard, BUSINESS_OWNER_ROLE } from './role.guard';

/**
 * Оставлен для обратной совместимости: пускает только владельцев бизнеса.
 * Новый код может использовать roleGuard(BUSINESS_OWNER_ROLE) напрямую.
 */
export const businessOwnerGuard = roleGuard(BUSINESS_OWNER_ROLE);
