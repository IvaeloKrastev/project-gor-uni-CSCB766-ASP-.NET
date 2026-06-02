import React, { useMemo, useState } from 'react';
import { createRoot } from 'react-dom/client';
import './styles.css';

const calculators = {
  loan: {
    title: 'Credit calculator',
    endpoint: '/api/calculators/loan',
    initial: {
      principal: 120000,
      annualInterestRate: 5.8,
      termMonths: 240,
      extraMonthlyPayment: 0,
    },
    fields: [
      ['principal', 'Principal', 'BGN'],
      ['annualInterestRate', 'Annual rate', '%'],
      ['termMonths', 'Term', 'months'],
      ['extraMonthlyPayment', 'Extra payment', 'BGN'],
    ],
  },
  refinancing: {
    title: 'Refinancing calculator',
    endpoint: '/api/calculators/refinancing',
    initial: {
      currentBalance: 90000,
      currentAnnualInterestRate: 7.2,
      remainingMonths: 180,
      newAnnualInterestRate: 5.1,
      newTermMonths: 180,
      closingCosts: 1200,
      prepaymentPenalty: 300,
    },
    fields: [
      ['currentBalance', 'Current balance', 'BGN'],
      ['currentAnnualInterestRate', 'Current rate', '%'],
      ['remainingMonths', 'Remaining term', 'months'],
      ['newAnnualInterestRate', 'New rate', '%'],
      ['newTermMonths', 'New term', 'months'],
      ['closingCosts', 'Closing costs', 'BGN'],
      ['prepaymentPenalty', 'Penalty', 'BGN'],
    ],
  },
  leasing: {
    title: 'Leasing calculator',
    endpoint: '/api/calculators/leasing',
    initial: {
      assetPrice: 35000,
      downPayment: 5000,
      residualValue: 14000,
      annualInterestRate: 6.5,
      termMonths: 48,
      acquisitionFee: 450,
    },
    fields: [
      ['assetPrice', 'Asset price', 'BGN'],
      ['downPayment', 'Down payment', 'BGN'],
      ['residualValue', 'Residual value', 'BGN'],
      ['annualInterestRate', 'Annual rate', '%'],
      ['termMonths', 'Term', 'months'],
      ['acquisitionFee', 'Acquisition fee', 'BGN'],
    ],
  },
};

function formatMoney(value) {
  return new Intl.NumberFormat('en-US', {
    style: 'currency',
    currency: 'BGN',
    maximumFractionDigits: 2,
  }).format(value ?? 0);
}

function formatValue(key, value) {
  if (key.toLowerCase().includes('months')) {
    return value ?? '-';
  }

  if (key.toLowerCase().includes('rate')) {
    return `${value ?? 0}%`;
  }

  return formatMoney(value);
}

function titleFromKey(key) {
  return key.replace(/([A-Z])/g, ' $1').replace(/^./, (letter) => letter.toUpperCase());
}

function App() {
  const [activeKey, setActiveKey] = useState('loan');
  const [forms, setForms] = useState(() =>
    Object.fromEntries(Object.entries(calculators).map(([key, config]) => [key, config.initial])),
  );
  const [result, setResult] = useState(null);
  const [error, setError] = useState('');
  const [isLoading, setIsLoading] = useState(false);

  const active = calculators[activeKey];
  const values = forms[activeKey];

  const summaryEntries = useMemo(() => {
    if (!result) {
      return [];
    }

    return Object.entries(result).filter(([key]) => key !== 'schedule');
  }, [result]);

  function updateField(name, value) {
    setForms((current) => ({
      ...current,
      [activeKey]: {
        ...current[activeKey],
        [name]: Number(value),
      },
    }));
  }

  async function submit(event) {
    event.preventDefault();
    setError('');
    setIsLoading(true);

    try {
      const response = await fetch(active.endpoint, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(values),
      });

      if (!response.ok) {
        const details = await response.json().catch(() => null);
        throw new Error(details?.message ?? 'The calculation could not be completed.');
      }

      setResult(await response.json());
    } catch (requestError) {
      setResult(null);
      setError(requestError.message);
    } finally {
      setIsLoading(false);
    }
  }

  function switchCalculator(key) {
    setActiveKey(key);
    setResult(null);
    setError('');
  }

  return (
    <main className="app-shell">
      <section className="workspace">
        <header className="topbar">
          <div>
            <h1>Finance Calculator</h1>
          </div>
        </header>

        <div className="tabs" role="tablist" aria-label="Calculator type">
          {Object.entries(calculators).map(([key, config]) => (
            <button
              className={key === activeKey ? 'tab active' : 'tab'}
              key={key}
              onClick={() => switchCalculator(key)}
              type="button"
            >
              {config.title}
            </button>
          ))}
        </div>

        <div className="content-grid">
          <form className="panel form-panel" onSubmit={submit}>
            <h2>{active.title}</h2>
            <div className="field-grid">
              {active.fields.map(([name, label, suffix]) => (
                <label className="field" key={name}>
                  <span>{label}</span>
                  <div className="input-wrap">
                    <input
                      min="0"
                      onChange={(event) => updateField(name, event.target.value)}
                      step="0.01"
                      type="number"
                      value={values[name]}
                    />
                    <small>{suffix}</small>
                  </div>
                </label>
              ))}
            </div>
            <button className="primary-action" disabled={isLoading} type="submit">
              {isLoading ? 'Calculating...' : 'Calculate'}
            </button>
            {error && <p className="error">{error}</p>}
          </form>

          <section className="panel result-panel" aria-live="polite">
            <h2>Result</h2>
            {summaryEntries.length === 0 ? (
              <p className="empty">Submit a calculator to see the result.</p>
            ) : (
              <div className="result-grid">
                {summaryEntries.map(([key, value]) => (
                  <div className="metric" key={key}>
                    <span>{titleFromKey(key)}</span>
                    <strong>{formatValue(key, value)}</strong>
                  </div>
                ))}
              </div>
            )}
          </section>
        </div>

        {result?.schedule?.length > 0 && (
          <section className="panel schedule-panel">
            <h2>First 12 months</h2>
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Month</th>
                    <th>Payment</th>
                    <th>Principal</th>
                    <th>Interest</th>
                    <th>Balance</th>
                  </tr>
                </thead>
                <tbody>
                  {result.schedule.slice(0, 12).map((row) => (
                    <tr key={row.month}>
                      <td>{row.month}</td>
                      <td>{formatMoney(row.payment)}</td>
                      <td>{formatMoney(row.principal)}</td>
                      <td>{formatMoney(row.interest)}</td>
                      <td>{formatMoney(row.balance)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </section>
        )}

        <details className="panel help-panel">
          <summary>Context help and formulas</summary>
          <div className="help-grid">
            <p>Credit payment: P * r * (1 + r)^n / ((1 + r)^n - 1), with zero-rate support.</p>
            <p>Refinancing compares remaining current cost with the new loan cost plus upfront fees.</p>
            <p>Leasing payment equals monthly depreciation plus finance charge using APR / 2400.</p>
          </div>
        </details>
      </section>
    </main>
  );
}

createRoot(document.getElementById('root')).render(<App />);
