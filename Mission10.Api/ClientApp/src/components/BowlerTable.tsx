import type { Bowler } from '../types/bowler';

type BowlerTableProps = {
  bowlers: Bowler[];
};

function formatName(bowler: Bowler) {
  return bowler.middleInitial
    ? `${bowler.firstName}, ${bowler.middleInitial}, ${bowler.lastName}`
    : `${bowler.firstName}, ${bowler.lastName}`;
}

export default function BowlerTable({ bowlers }: BowlerTableProps) {
  return (
    <div className="table-wrapper">
      <table>
        <thead>
          <tr>
            <th>Bowler Name (First, Middle, Last)</th>
            <th>Team Name</th>
            <th>Address</th>
            <th>City</th>
            <th>State</th>
            <th>Zip</th>
            <th>Phone Number</th>
          </tr>
        </thead>
        <tbody>
          {bowlers.map((bowler) => (
            <tr key={bowler.id}>
              <td>{formatName(bowler)}</td>
              <td>{bowler.teamName}</td>
              <td>{bowler.address}</td>
              <td>{bowler.city}</td>
              <td>{bowler.state}</td>
              <td>{bowler.zip}</td>
              <td>{bowler.phoneNumber}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
