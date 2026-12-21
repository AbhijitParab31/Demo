// About this file:
// Tests for SummaryBar: the three numbers are shown.

import { render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';
import { SummaryBar } from '../components/SummaryBar';

describe('SummaryBar', () => {
  it('shows the total, done and overdue numbers', () => {
    render(<SummaryBar summary={{ total: 6, done: 1, overdue: 2 }} />);
    expect(screen.getByText('Total').parentElement).toHaveTextContent('6');
    expect(screen.getByText('Done').parentElement).toHaveTextContent('1');
    expect(screen.getByText('Overdue').parentElement).toHaveTextContent('2');
  });
});
