// About this file:
// Runs before every test file: adds checks such as toBeInTheDocument(),
// and clears the page after each test.

import '@testing-library/jest-dom/vitest';
import { cleanup } from '@testing-library/react';
import { afterEach } from 'vitest';

afterEach(() => cleanup());
