import * as React from 'react'
import Chip from '@mui/material/Chip'
import Stack from '@mui/material/Stack'

const LabelEnv = ({env }) => {
  return (
    <Stack spacing={1} alignItems="left">
      <Stack direction="row" spacing={1}>
        <Chip label={env||"develop"} color="primary" variant="filled"/>
      </Stack>
    </Stack>
  )
}

export default LabelEnv